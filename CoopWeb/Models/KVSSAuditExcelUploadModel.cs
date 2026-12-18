using Cooperative.DBConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;

namespace Cooperative.Models
{
    public class KVSSAuditExcelUpload
    {
        private readonly DBFactoryMSSQL objDBAccess = new DBFactoryMSSQL();

        private const int ShareCapitalMaxRows = 5000;
        private const int ShareCapitalMaxScannedRows = 10000;
        private const int ShareCapitalErrorLimit = 100;
        private static readonly string[] ShareCapitalHeaders =
        {
            "sno", "membershipno", "nameofmembershareholder", null,
            "address", "categoryofmember", "noofsharesheld", "facevaluepershare",
            "totalsharecapital", "remarks"
        };

        internal const string PersonalExpensesFormatId = "share-capital-personal-expenses";
        internal const string SocietiesStoresFormatId = "share-capital-societies-stores";
        internal const string MemberDepositsFormatId = "member-deposits";
        internal const string FixedAssetsandEquipmentFormatId = "Fixed-Assets-and-Equipment";
        internal const string LoanAndAdvanceToMemberFormatId = "Loan-and-Advance-to-Member";

        private const string MemberDepositsTableType = "dbo.KVSSAuditMemberDepositsRowType";
        private const string FixedAssetsandEquipmentTableType = "dbo.KVSSAuditFixedAssetsandEquipmentRowType";
        private const string LoanAndAdvanceToMemberTableType = "dbo.KVSSAuditLoanOutstandingRowType";

        internal sealed class ExcelFormat
        {
            internal readonly string TemplateFileName;
            internal readonly string FourthColumnName;
            internal readonly string FourthColumnLabel;
            internal readonly string ProcedureName;
            internal readonly string TableTypeName;

            internal ExcelFormat(string templateFileName, string fourthColumnName,
                string fourthColumnLabel, string procedureName, string tableTypeName)
            {
                TemplateFileName = templateFileName;
                FourthColumnName = fourthColumnName;
                FourthColumnLabel = fourthColumnLabel;
                ProcedureName = procedureName;
                TableTypeName = tableTypeName;
            }
        }

        private static readonly Dictionary<string, ExcelFormat> Formats =
            new Dictionary<string, ExcelFormat>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    PersonalExpensesFormatId,
                    new ExcelFormat("ShareCapitalPersonalExpencesTemplate.xlsx",
                        "FatherHusbandName", "Father/Husband Name",
                        "dbo.USP_KVSSAuditShareCapitalPersonalExpencesUpload",
                        "dbo.KVSSAuditShareCapitalPersonalExpencesDetailsRowType")
                },
                {
                    SocietiesStoresFormatId,
                    new ExcelFormat("ShareCapitalSocietiesStoresTemplate.xlsx",
                        "TypeOfSociety", "Type Of Society",
                        "dbo.USP_KVSSAuditShareCapitalSocietiesStoresUpload",
                        "dbo.KVSSShareCapitalSocietiesStoresRowType")
                },
                {
                    MemberDepositsFormatId,
                    new ExcelFormat(
                        "MemberDepositsTemplate.xlsx",
                        "FatherHusbandName",
                        "Father/Husband Name",
                        "dbo.USP_KVSSAuditMemberDepositsUpload",
                        MemberDepositsTableType)
                },
                {
                    FixedAssetsandEquipmentFormatId,
                    new ExcelFormat(
                        "FixedAssetsandEquipment.xlsx",
                        "FatherHusbandName",
                        "Father/Husband Name",
                        "dbo.USP_KVSSAuditFixedAssetsAndEquipmentUpload",
                        FixedAssetsandEquipmentTableType)
                },
                {
                    LoanAndAdvanceToMemberFormatId,
                    new ExcelFormat(
                        "LoanandAdvancetoMemberTemplate.xlsx",
                        "FatherHusbandName",
                        "Father/Husband Name",
                        "dbo.USP_KVSSAuditLoanOutstandingUpload",
                        LoanAndAdvanceToMemberTableType)
                }
            };

        internal static ExcelFormat FindFormat(string formatId)
        {
            ExcelFormat format;
            return formatId != null && Formats.TryGetValue(formatId, out format) ? format : null;
        }

        internal static DataTable ReadExcel(System.IO.Stream stream, ExcelFormat format, out List<string> errors)
        {
            if (format.TableTypeName == MemberDepositsTableType)
                return ReadMemberDepositsExcel(stream, out errors);

            if (format.TableTypeName == FixedAssetsandEquipmentTableType)
                return ReadFixedAssetsAndEquipmentExcel(stream, out errors);

            if (format.TableTypeName == LoanAndAdvanceToMemberTableType)
                return ReadLoanOutstandingExcel(stream, out errors);

            errors = new List<string>();
            var headers = (string[])ShareCapitalHeaders.Clone();
            headers[3] = NormalizeShareCapitalHeader(format.FourthColumnLabel);

            var rows = new DataTable();
            rows.Columns.Add("ExcelRow", typeof(int));
            rows.Columns.Add("SerialNo", typeof(int));
            rows.Columns.Add("MembershipNo", typeof(string));
            rows.Columns.Add("MemberName", typeof(string));
            rows.Columns.Add(format.FourthColumnName, typeof(string));
            rows.Columns.Add("Address", typeof(string));
            rows.Columns.Add("MemberCategory", typeof(string));
            rows.Columns.Add("SharesHeld", typeof(int));
            rows.Columns.Add("FaceValue", typeof(decimal));
            rows.Columns.Add("TotalShareCapital", typeof(decimal));
            rows.Columns.Add("Remarks", typeof(string));

            var serialNumbers = new HashSet<int>();
            var membershipNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var reader = ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(stream,
                    new ExcelDataReader.ExcelReaderConfiguration { LeaveOpen = true }))
                {
                    int excelRow = 0;
                    bool headerFound = false;
                    bool footerFound = false;
                    while (reader.Read())
                    {
                        excelRow++;
                        if (excelRow > ShareCapitalMaxScannedRows)
                        {
                            errors.Add("First worksheet exceeds 10,000 rows.");
                            break;
                        }

                        var cells = new string[headers.Length];
                        for (int i = 0; i < cells.Length; i++)
                            cells[i] = i < reader.FieldCount
                                ? ShareCapitalCellText(reader.GetValue(i), i)
                                : "";

                        if (!headerFound)
                        {
                            if (headers.Select((header, i) =>
                                header == NormalizeShareCapitalHeader(cells[i])).All(matches => matches))
                            {
                                headerFound = true;
                                continue;
                            }
                            if (excelRow >= 20)
                                break;
                            continue;
                        }

                        // Empty template rows may contain a serial number and a zero formula in I.
                        if (cells.Skip(1).Take(7).All(string.IsNullOrEmpty) && cells[9].Length == 0
                            && (cells[8].Length == 0 || cells[8] == "0")
                            && (cells[0].Length == 0 || System.Text.RegularExpressions.Regex.IsMatch(cells[0], @"\A[0-9]+\z")))
                            continue;

                        string first = NormalizeShareCapitalHeader(cells[0]);
                        if (first == "total" && cells.Skip(1).Take(5).All(string.IsNullOrEmpty)
                            && cells[7].Length == 0 && cells[9].Length == 0)
                        {
                            footerFound = true;
                            continue;
                        }

                        if (footerFound || rows.Rows.Count >= ShareCapitalMaxRows)
                        {
                            errors.Add(footerFound ? "Row " + excelRow + ": data below the TOTAL row."
                                : "Maximum 5,000 member rows per upload.");
                            break;
                        }

                        var rowErrors = new List<string>();
                        int serialNo;
                        if (!int.TryParse(cells[0], System.Globalization.NumberStyles.None,
                            System.Globalization.CultureInfo.InvariantCulture, out serialNo) || serialNo <= 0)
                            rowErrors.Add("S.No. must be a positive whole number.");
                        else if (!serialNumbers.Add(serialNo))
                            rowErrors.Add("Duplicate S.No.");

                        ValidateShareCapitalText(cells[1], "Membership No.", 50, true, rowErrors);
                        ValidateShareCapitalText(cells[2], "Member Name", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[3], format.FourthColumnLabel, 200, true, rowErrors);
                        ValidateShareCapitalText(cells[4], "Address", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[5], "Category", 100, true, rowErrors);
                        ValidateShareCapitalText(cells[9], "Remarks", 500, true, rowErrors);
                        // For zero-padded identifiers, preserve the value by requiring Excel Text.
                        if (cells[1].Length > 0 && !(reader.GetValue(1) is string))
                            rowErrors.Add("Membership No. must be stored as Excel Text. Re-enter it after setting column B to Text.");
                        if (cells[1].Length > 0 && !membershipNumbers.Add(cells[1]))
                            rowErrors.Add("Duplicate Membership No.");

                        var culture = System.Globalization.CultureInfo.InvariantCulture;
                        int shares;
                        decimal faceValue;
                        if (!int.TryParse(cells[6], System.Globalization.NumberStyles.None, culture, out shares)
                            || shares <= 0)
                            rowErrors.Add("No. of Shares Held must be a positive whole number.");
                        if (!decimal.TryParse(cells[7], System.Globalization.NumberStyles.AllowDecimalPoint,
                            culture, out faceValue) || faceValue <= 0 || faceValue > 999999999999.99m
                            || decimal.Round(faceValue, 2) != faceValue)
                            rowErrors.Add("Face Value per Share must be positive with up to two decimal places.");
                        if (shares > 0 && faceValue > 0 && faceValue <= 999999999999.99m && shares * faceValue > 99999999999999999.99m)
                            rowErrors.Add("Total Share Capital exceeds the allowed amount.");

                        decimal excelTotal;
                        if (!decimal.TryParse(cells[8], System.Globalization.NumberStyles.AllowDecimalPoint,
                            culture, out excelTotal) || excelTotal <= 0 || decimal.Round(excelTotal, 2) != excelTotal)
                            rowErrors.Add("Total Share Capital is required and must be a positive amount with up to two decimal places.");
                        else if (shares > 0 && faceValue > 0 && faceValue <= 999999999999.99m
                            && excelTotal != shares * faceValue)
                            rowErrors.Add("Total Share Capital must equal Shares Held × Face Value.");

                        if (rowErrors.Count == 0)
                        {
                            rows.Rows.Add(
                                excelRow,
                                serialNo,
                                cells[1],
                                cells[2],
                                cells[3],
                                cells[4],
                                cells[5],
                                shares,
                                faceValue,
                                excelTotal,
                                cells[9]
                            );
                        }
                        else
                        {
                            errors.Add("Row " + excelRow + ": " + string.Join(" ", rowErrors));

                            if (errors.Count >= ShareCapitalErrorLimit)
                            {
                                errors.Add("Showing the first 100 invalid rows.");
                                break;
                            }
                        }
                    }

                    if (!headerFound)
                        errors.Add("The workbook does not match the selected template. Expected share capital headers in columns A–J, including " + format.FourthColumnLabel + " in column D.");
                    else if (rows.Rows.Count == 0 && errors.Count == 0)
                        errors.Add("No member data found.");
                }
            }
            catch (Exception ex) when (ex is ExcelDataReader.Exceptions.ExcelReaderException
                || ex is System.IO.IOException || ex is System.Xml.XmlException
                || ex is FormatException || ex is InvalidOperationException)
            {
                errors.Clear();
                errors.Add("Excel workbook could not be read. Open it in Excel and save it as a valid .xlsx file.");
            }

            return rows;
        }

        private static DataTable ReadLoanOutstandingExcel(System.IO.Stream stream, out List<string> errors)
        {
            errors = new List<string>();
            var rows = new DataTable();
            rows.Columns.Add("ExcelRow", typeof(int));
            rows.Columns.Add("SerialNo", typeof(int));
            rows.Columns.Add("MemberName", typeof(string));
            rows.Columns.Add("FatherHusbandName", typeof(string));
            rows.Columns.Add("MembershipNo", typeof(string));
            rows.Columns.Add("NatureOfLoanAdvance", typeof(string));
            rows.Columns.Add("DateOfAdvanceOutstanding", typeof(DateTime));
            rows.Columns.Add("OutstandingPrincipal", typeof(decimal));
            rows.Columns.Add("OutstandingInterest", typeof(decimal));
            rows.Columns.Add("OverdueInterest", typeof(decimal));
            rows.Columns.Add("PeriodOfOverdue", typeof(int));
            rows.Columns.Add("Standard", typeof(decimal));
            rows.Columns.Add("SubStandard", typeof(decimal));
            rows.Columns.Add("DoubtfulI", typeof(decimal));
            rows.Columns.Add("DoubtfulII", typeof(decimal));
            rows.Columns.Add("DoubtfulIII", typeof(decimal));
            rows.Columns.Add("LossAsset", typeof(decimal));

            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var integerStyle = System.Globalization.NumberStyles.None;
            var moneyStyle = System.Globalization.NumberStyles.AllowDecimalPoint;
            var dateFormats = new[] { "d-M-yyyy", "d/M/yyyy", "yyyy-MM-dd" };
            var serialNumbers = new HashSet<int>();

            // A–F and I–J span both header rows. G–H and K–P have subheadings.
            var topHeaders = new[]
            {
"sno", "nameofmember", "fatherhusbandname", "membershipno",
"natureofloanadvance", "dateofadvanceoutstanding",
"totaloutstanding", null, "overdueinterest", "periodofoverdue",
"classificationofoutstandingamount", null, null, null, null, null
};
            var amountIndexes = new[] { 6, 7, 8, 10, 11, 12, 13, 14, 15 };
            var amountLabels = new[]
            {
"Outstanding Principal", "Outstanding Interest", "Overdue Interest",
"Standard", "Sub-Standard", "Doubtful-I", "Doubtful-II", "Doubtful-III", "Loss Asset"
};

            int excelRow = 0;
            int dataRowCount = 0;
            int topHeaderRow = 0;
            string headerMismatch = null;
            int closestHeaderMismatchCount = int.MaxValue;
            bool headerFound = false;
            bool footerFound = false;

            try
            {
                using (var reader = ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(
                    stream, new ExcelDataReader.ExcelReaderConfiguration { LeaveOpen = true }))
                {
                    while (reader.Read())
                    {
                        if (++excelRow > ShareCapitalMaxScannedRows)
                        {
                            errors.Add("First worksheet exceeds 10,000 rows.");
                            break;
                        }

                        var values = new object[16];
                        var cells = new string[16];
                        for (int i = 0; i < cells.Length; i++)
                        {
                            values[i] = i < reader.FieldCount ? reader.GetValue(i) : null;
                            cells[i] = values[i] is double
                                ? ((double)values[i]).ToString("0.###############", culture)
                                : Convert.ToString(values[i], culture).Trim();
                        }

                        if (!headerFound)
                        {
                            var normalized = cells.Select(NormalizeShareCapitalHeader).ToArray();

                            if (topHeaderRow != 0)
                            {
                                var invalid = new List<string>();
                                string principal = System.Text.RegularExpressions.Regex.Replace(
                                    cells[6], @"[\s​-‍﻿]+", "");
                                string interest = System.Text.RegularExpressions.Regex.Replace(
                                    cells[7], @"[\s​-‍﻿]+", "");

                                if (!principal.Contains("मूल") && !principal.Contains("मुल")
                                    && normalized[6] != "principal" && normalized[6] != "outstandingprincipal")
                                    invalid.Add("G (Principal / मूल राशि)");

                                if (!interest.Contains("ब्याज") && normalized[7] != "interest"
                                    && normalized[7] != "outstandinginterest")
                                    invalid.Add("H (Interest / ब्याज)");

                                if (normalized[10] != "standard") invalid.Add("K (Standard)");
                                if (normalized[11] != "substandard") invalid.Add("L (Sub-Standard)");
                                var doubtfulSuffixes = new[] { "(?:i|l|1)", "(?:ii|ll|2)", "(?:iii|lll|3)" };
                                var doubtfulLabels = new[] { "I", "II", "III" };

                                for (int i = 0; i < doubtfulSuffixes.Length; i++)
                                {
                                    string original = cells[12 + i];
                                    string englishHeading = original.Normalize(System.Text.NormalizationForm.FormKC);
                                    int subtitleStart = englishHeading.IndexOf('(');
                                    if (subtitleStart >= 0)
                                        englishHeading = englishHeading.Substring(0, subtitleStart);

                                    string heading = System.Text.RegularExpressions.Regex.Replace(
                                        englishHeading.ToLowerInvariant(), "[^a-z0-9]", "");

                                    if (!System.Text.RegularExpressions.Regex.IsMatch(
                                        heading, @"\Adoubtfu(?:l|ll)" + doubtfulSuffixes[i] + @"\z"))
                                    {
                                        invalid.Add(((char)('M' + i)) + " (expected Doubtful-"
                                            + doubtfulLabels[i] + ", found: " + original + ")");
                                    }
                                }

                                if (normalized[15] != "lossasset") invalid.Add("P (Loss Asset)");

                                if (invalid.Count > 0)
                                {
                                    errors.Add("Excel row " + excelRow
                                        + ": check Loan Outstanding subheadings in "
                                        + string.Join(", ", invalid) + ".");
                                    break;
                                }

                                headerFound = true;
                                continue;
                            }

                            var mismatches = new List<string>();
                            for (int i = 0; i < topHeaders.Length; i++)
                            {
                                if (topHeaders[i] == null || normalized[i] == topHeaders[i])
                                    continue;

                                // Accept common English variations of the same headings.
                                if ((i == 0 && normalized[i] == "srno")
                                    || (i == 1 && normalized[i] == "membername")
                                    || (i == 3 && normalized[i] == "membershipnumber")
                                    || (i == 5 && normalized[i] == "dateofadvanceoroutstanding")
                                    || (i == 8 && (
                                        normalized[i] == "interestoverdue"
                                        || normalized[i] == "totaloverdueinterest"
                                        || normalized[i].StartsWith("overdueinterest", StringComparison.Ordinal)
                                        || (cells[i].Contains("अवधिपार") && cells[i].Contains("ब्याज"))))
                                    || (i == 9 && normalized[i] == "overdueperiod"))
                                    continue;

                                mismatches.Add(((char)('A' + i)).ToString()
                                    + " (expected " + topHeaders[i] + ")");
                            }

                            if (mismatches.Count == 0)
                            {
                                topHeaderRow = excelRow;
                                continue;
                            }

                            if (mismatches.Count < closestHeaderMismatchCount && mismatches.Count <= 5)
                            {
                                closestHeaderMismatchCount = mismatches.Count;
                                headerMismatch = "Excel row " + excelRow
                                    + ": check Loan Outstanding headings in "
                                    + string.Join(", ", mismatches) + ".";
                            }

                            if (excelRow >= 20)
                                break;

                            continue;
                        }

                        int serialNo;
                        bool validSerial = int.TryParse(cells[0], integerStyle, culture, out serialNo)
                            && serialNo > 0;

                        if ((cells[0].Length == 0 || validSerial) && cells.Skip(1).All(string.IsNullOrEmpty))
                            continue;

                        if (!footerFound && NormalizeShareCapitalHeader(cells[0]) == "total"
                            && cells.Skip(1).Take(5).All(string.IsNullOrEmpty))
                        {
                            footerFound = true;
                            continue;
                        }

                        if (footerFound)
                        {
                            errors.Add("Row " + excelRow + ": data below the TOTAL row.");
                            break;
                        }

                        if (++dataRowCount > ShareCapitalMaxRows)
                        {
                            errors.Add("Maximum 5,000 loan rows per upload.");
                            break;
                        }

                        var rowErrors = new List<string>();
                        if (!validSerial)
                            rowErrors.Add("S.No. must be a positive whole number.");
                        else if (!serialNumbers.Add(serialNo))
                            rowErrors.Add("Duplicate S.No.");

                        ValidateShareCapitalText(cells[1], "Name of Member", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[2], "Father/Husband Name", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[3], "Membership No.", 50, true, rowErrors);
                        ValidateShareCapitalText(cells[4], "Nature of Loan/Advance", 200, true, rowErrors);

                        if (cells[3].Length > 0 && !(values[3] is string)
                            && !System.Text.RegularExpressions.Regex.IsMatch(cells[3], @"\A[0-9]{1,15}\z"))
                        {
                            rowErrors.Add("Membership No. must be text or a whole numeric identifier up to 15 digits.");
                        }

                        DateTime advanceDate;
                        if (values[5] is DateTime)
                        {
                            advanceDate = ((DateTime)values[5]).Date;
                        }
                        else if (!DateTime.TryParseExact(cells[5], dateFormats, culture,
                            System.Globalization.DateTimeStyles.None, out advanceDate))
                        {
                            rowErrors.Add("Date of Advance/Outstanding must be a valid date. Use dd-MM-yyyy.");
                        }

                        int periodOfOverdue;
                        if (!int.TryParse(cells[9], integerStyle, culture, out periodOfOverdue))
                            rowErrors.Add("Period of Overdue must be a non-negative whole number.");

                        var amounts = new decimal[amountIndexes.Length];
                        for (int i = 0; i < amountIndexes.Length; i++)
                        {
                            string amount = cells[amountIndexes[i]];
                            if (i != 0 && amount.Length == 0)
                                continue;

                            if (!decimal.TryParse(amount, moneyStyle, culture, out amounts[i])
                                || amounts[i] < 0 || amounts[i] > 99999999999999999.99m
                                || decimal.Round(amounts[i], 2) != amounts[i])
                            {
                                rowErrors.Add(amountLabels[i] + " must be a non-negative amount with up to two decimal places.");
                            }
                        }

                        if (rowErrors.Count == 0)
                        {
                            rows.Rows.Add(excelRow, serialNo, cells[1], cells[2], cells[3], cells[4],
                                advanceDate, amounts[0], amounts[1], amounts[2], periodOfOverdue,
                                amounts[3], amounts[4], amounts[5], amounts[6], amounts[7], amounts[8]);
                        }
                        else
                        {
                            errors.Add("Row " + excelRow + ": " + string.Join(" ", rowErrors));
                            if (errors.Count >= ShareCapitalErrorLimit)
                            {
                                errors.Add("Showing the first 100 invalid rows.");
                                break;
                            }
                        }
                    }
                }

                if (!headerFound && errors.Count == 0)
                {
                    errors.Add(topHeaderRow != 0
                        ? "Loan Outstanding subheading row is missing after Excel row " + topHeaderRow + "."
                        : headerMismatch ?? "Expected the two Loan Outstanding header rows in columns A–P on the first worksheet.");
                }
                else if (headerFound && rows.Rows.Count == 0 && errors.Count == 0)
                    errors.Add("No Loan Outstanding data found.");
            }
            catch (Exception ex) when (
                ex is ExcelDataReader.Exceptions.ExcelReaderException
                || ex is System.IO.IOException
                || ex is System.Xml.XmlException
                || ex is FormatException
                || ex is InvalidOperationException)
            {
                errors.Clear();
                errors.Add("Excel workbook could not be read. Save it as a valid .xlsx file.");
            }

            if (errors.Count > 0)
                rows.Clear();

            return rows;
        }



        private static DataTable ReadMemberDepositsExcel(System.IO.Stream stream, out List<string> errors)
        {
            errors = new List<string>();

            var rows = new DataTable();
            rows.Columns.Add("ExcelRow", typeof(int));
            rows.Columns.Add("SerialNo", typeof(int));
            rows.Columns.Add("MembershipNo", typeof(string));
            rows.Columns.Add("MemberName", typeof(string));
            rows.Columns.Add("FatherHusbandName", typeof(string));
            rows.Columns.Add("Address", typeof(string));
            rows.Columns.Add("TotalDeposit", typeof(decimal));
            rows.Columns.Add("Remarks", typeof(string));

            var headers = new[]
            {
                "sno", "membershipno", "nameofmembershareholder",
                "fatherhusbandname", "address", "totaldeposit", "remarks"
            };

            var serialNumbers = new HashSet<int>();
            var membershipNumbers = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var integerStyle = System.Globalization.NumberStyles.None;
            var depositStyle = System.Globalization.NumberStyles.AllowDecimalPoint;

            bool headerFound = false;
            bool footerFound = false;
            int excelRow = 0;
            int memberRowCount = 0;

            try
            {
                using (var reader = ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(
                    stream, new ExcelDataReader.ExcelReaderConfiguration { LeaveOpen = true }))
                {
                    while (reader.Read())
                    {
                        excelRow++;

                        if (excelRow > ShareCapitalMaxScannedRows)
                        {
                            errors.Add("First worksheet exceeds 10,000 rows.");
                            break;
                        }

                        var cells = new string[headers.Length];
                        for (int i = 0; i < cells.Length; i++)
                        {
                            object value = i < reader.FieldCount ? reader.GetValue(i) : null;
                            cells[i] = i == 5 && value is double
                                ? ((double)value).ToString("0.###############", culture)
                                : Convert.ToString(value, culture).Trim();
                        }

                        if (!headerFound)
                        {
                            if (headers.Select((header, i) =>
                                header == NormalizeShareCapitalHeader(cells[i]))
                                .All(matches => matches))
                            {
                                headerFound = true;
                            }
                            else if (excelRow >= 20)
                            {
                                break;
                            }

                            continue;
                        }

                        int serialNo;
                        bool validSerialNo = int.TryParse(
                            cells[0], integerStyle, culture, out serialNo) && serialNo > 0;

                        // An unused template row may already contain its serial number.
                        if ((cells[0].Length == 0 || validSerialNo)
                            && cells.Skip(1).All(string.IsNullOrEmpty))
                        {
                            continue;
                        }

                        // The merged TOTAL label starts in A. F may contain the sum.
                        if (NormalizeShareCapitalHeader(cells[0]) == "total"
                            && cells.Skip(1).Take(4).All(string.IsNullOrEmpty)
                            && cells[6].Length == 0)
                        {
                            footerFound = true;
                            continue;
                        }

                        if (footerFound)
                        {
                            errors.Add("Row " + excelRow + ": data below the TOTAL row.");
                            break;
                        }

                        if (++memberRowCount > ShareCapitalMaxRows)
                        {
                            errors.Add("Maximum 5,000 member rows per upload.");
                            break;
                        }

                        var rowErrors = new List<string>();

                        if (!validSerialNo)
                            rowErrors.Add("S.No. must be a positive whole number.");
                        else if (!serialNumbers.Add(serialNo))
                            rowErrors.Add("Duplicate S.No.");

                        ValidateShareCapitalText(cells[1], "Membership No.", 50, true, rowErrors);
                        ValidateShareCapitalText(cells[2], "Member Name", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[3], "Father/Husband Name", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[4], "Address", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[6], "Remarks", 500, true, rowErrors);

                        if (cells[1].Length > 0)
                        {
                            if (!(reader.GetValue(1) is string))
                                rowErrors.Add("Membership No. must be stored as Excel Text.");

                            if (!membershipNumbers.Add(cells[1]))
                                rowErrors.Add("Duplicate Membership No.");
                        }

                        decimal totalDeposit;
                        if (!decimal.TryParse(cells[5], depositStyle, culture, out totalDeposit)
                            || totalDeposit <= 0
                            || totalDeposit > 99999999999999999.99m
                            || decimal.Round(totalDeposit, 2) != totalDeposit)
                        {
                            rowErrors.Add(
                                "Total Deposit must be a positive amount with up to two decimal places.");
                        }

                        if (rowErrors.Count == 0)
                        {
                            rows.Rows.Add(excelRow, serialNo, cells[1], cells[2],
                                cells[3], cells[4], totalDeposit, cells[6]);
                        }
                        else
                        {
                            errors.Add("Row " + excelRow + ": " + string.Join(" ", rowErrors));

                            if (errors.Count >= ShareCapitalErrorLimit)
                            {
                                errors.Add("Showing the first 100 invalid rows.");
                                break;
                            }
                        }
                    }
                }

                if (!headerFound)
                {
                    errors.Add(
                        "Expected Member Deposits headers in columns A–G within the first 20 rows.");
                }
                else if (rows.Rows.Count == 0 && errors.Count == 0)
                {
                    errors.Add("No member deposit data found.");
                }
            }
            catch (Exception ex) when (
                ex is ExcelDataReader.Exceptions.ExcelReaderException
                || ex is System.IO.IOException
                || ex is System.Xml.XmlException
                || ex is FormatException
                || ex is InvalidOperationException)
            {
                rows.Clear();
                errors.Clear();
                errors.Add(
                    "Excel workbook could not be read. Open it in Excel and save it as a valid .xlsx file.");
            }

            return rows;
        }

        private static DataTable ReadFixedAssetsAndEquipmentExcel(System.IO.Stream stream, out List<string> errors)
        {
            errors = new List<string>();

            var rows = new DataTable();
            rows.Columns.Add("ExcelRow", typeof(int));
            rows.Columns.Add("SerialNo", typeof(int));
            rows.Columns.Add("NameofArticle", typeof(string));
            rows.Columns.Add("FixAssestsType", typeof(string));
            rows.Columns.Add("DateofPurchase", typeof(DateTime));
            rows.Columns.Add("SupplierNameAndBill", typeof(string));
            rows.Columns.Add("Quantity", typeof(int));
            rows.Columns.Add("Rateperunit", typeof(decimal));
            rows.Columns.Add("TotalCost", typeof(decimal));
            rows.Columns.Add("IssuedTo", typeof(string));
            rows.Columns.Add("CurrentCondition", typeof(string));
            rows.Columns.Add("Remarks", typeof(string));

            // Normalized Excel headings in A–K order.
            var headers = new[]
            {
                "sno",                  // A: S.No.
                "nameofarticleasset",   // B: Name of Article / Asset
                "typeoffixassests",      // C: Type of Fix Assests
                "dateofpurchase",       // D: Date of Purchase
                "suppliernamebillno",   // E: Supplier Name & Bill No.
                "quantity",             // F: Quantity
                "rateperunit",          // G: Rate per unit (₹)
                "totalcost",            // H: Total Cost (₹)
                "issuedto",             // I: Issued To
                "currentcondition",     // J: Current Condition
                "remarksdisposedscrap"  // K: Remarks (Disposed/Scrap)
            };

            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var wholeNumber = System.Globalization.NumberStyles.None;
            var amountStyle = System.Globalization.NumberStyles.AllowDecimalPoint;
            var dateFormats = new[] { "d/M/yyyy", "d-M-yyyy", "yyyy-MM-dd" };

            const decimal maxAmount = 9999999999999999.99m; // DECIMAL(18,2)

            var serialNumbers = new HashSet<int>();
            bool headerFound = false;
            bool footerFound = false;
            int excelRow = 0;
            int dataRowCount = 0;

            try
            {
                using (var reader = ExcelDataReader.ExcelReaderFactory.CreateOpenXmlReader(
                    stream, new ExcelDataReader.ExcelReaderConfiguration { LeaveOpen = true }))
                {
                    while (reader.Read())
                    {
                        if (++excelRow > ShareCapitalMaxScannedRows)
                        {
                            errors.Add("First worksheet exceeds 10,000 rows.");
                            break;
                        }

                        var cells = new string[headers.Length];
                        for (int i = 0; i < cells.Length; i++)
                        {
                            object value = i < reader.FieldCount ? reader.GetValue(i) : null;

                            cells[i] = (i == 6 || i == 7) && value is double
                                ? ((double)value).ToString("0.###############", culture)
                                : Convert.ToString(value, culture).Trim();
                        }

                        if (!headerFound)
                        {
                            headerFound = headers.Select((header, i) =>
                                    header == NormalizeShareCapitalHeader(cells[i]))
                                .All(matches => matches);

                            if (!headerFound && excelRow >= 20)
                                break;

                            continue;
                        }

                        int serialNo;
                        bool validSerialNo = int.TryParse(
                            cells[0], wholeNumber, culture, out serialNo) && serialNo > 0;

                        // Ignore unused template rows, including prefilled serial numbers.
                        if ((cells[0].Length == 0 || validSerialNo)
                            && cells.Skip(1).All(string.IsNullOrEmpty))
                        {
                            continue;
                        }

                        // A merged TOTAL label may be followed by a sum in column H.
                        if (NormalizeShareCapitalHeader(cells[0]) == "total"
                            && cells.Skip(1).Take(6).All(string.IsNullOrEmpty)
                            && cells.Skip(8).All(string.IsNullOrEmpty))
                        {
                            footerFound = true;
                            continue;
                        }

                        if (footerFound)
                        {
                            errors.Add("Row " + excelRow + ": data below the TOTAL row.");
                            break;
                        }

                        if (++dataRowCount > ShareCapitalMaxRows)
                        {
                            errors.Add("Maximum 5,000 asset rows per upload.");
                            break;
                        }

                        var rowErrors = new List<string>();

                        if (!validSerialNo)
                            rowErrors.Add("S.No. must be a positive whole number.");
                        else if (!serialNumbers.Add(serialNo))
                            rowErrors.Add("Duplicate S.No.");

                        ValidateShareCapitalText(cells[1], "Name of Article", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[2], "Fixed Assets Type", 200, true, rowErrors);
                        ValidateShareCapitalText(cells[4], "Supplier Name and Bill", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[8], "Issued To", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[9], "Current Condition", 500, true, rowErrors);
                        ValidateShareCapitalText(cells[10], "Remarks", 500, true, rowErrors);

                        DateTime purchaseDate;
                        object dateValue = reader.FieldCount > 3 ? reader.GetValue(3) : null;

                        if (dateValue is DateTime)
                        {
                            purchaseDate = ((DateTime)dateValue).Date;
                        }
                        else if (!DateTime.TryParseExact(
                            cells[3], dateFormats, culture,
                            System.Globalization.DateTimeStyles.None, out purchaseDate))
                        {
                            rowErrors.Add("Date of Purchase must be a valid date. Use dd/MM/yyyy.");
                        }

                        int quantity;
                        if (!int.TryParse(cells[5], wholeNumber, culture, out quantity)
                            || quantity <= 0)
                        {
                            rowErrors.Add("Quantity must be a positive whole number.");
                        }

                        decimal ratePerUnit;
                        if (!decimal.TryParse(cells[6], amountStyle, culture, out ratePerUnit)
                            || ratePerUnit < 0 || ratePerUnit > maxAmount
                            || decimal.Round(ratePerUnit, 2) != ratePerUnit)
                        {
                            rowErrors.Add(
                                "Rate per Unit must be a non-negative amount within DECIMAL(18,2).");
                        }

                        decimal totalCost;
                        if (!decimal.TryParse(cells[7], amountStyle, culture, out totalCost)
                            || totalCost < 0 || totalCost > maxAmount
                            || decimal.Round(totalCost, 2) != totalCost)
                        {
                            rowErrors.Add(
                                "Total Cost must be a non-negative amount within DECIMAL(18,2).");
                        }

                        if (rowErrors.Count == 0)
                        {
                            rows.Rows.Add(
                                excelRow, serialNo, cells[1], cells[2], purchaseDate,
                                cells[4], quantity, ratePerUnit, totalCost,
                                cells[8], cells[9], cells[10]);

                            continue;
                        }

                        errors.Add("Row " + excelRow + ": " + string.Join(" ", rowErrors));

                        if (errors.Count >= ShareCapitalErrorLimit)
                        {
                            errors.Add("Showing the first 100 invalid rows.");
                            break;
                        }
                    }
                }

                if (!headerFound)
                {
                    errors.Add(
                        "Expected Fixed Assets and Equipment headers in columns A–K within the first 20 rows.");
                }
                else if (rows.Rows.Count == 0 && errors.Count == 0)
                {
                    errors.Add("No Fixed Assets and Equipment data found.");
                }
            }
            catch (Exception ex) when (ex is ExcelDataReader.Exceptions.ExcelReaderException
                || ex is System.IO.IOException
                || ex is System.Xml.XmlException
                || ex is FormatException
                || ex is InvalidOperationException)
            {
                errors.Clear();
                errors.Add(
                    "Excel workbook could not be read. Open it in Excel and save it as a valid .xlsx file.");
            }

            // The entire workbook must pass validation before any rows are saved.
            if (errors.Count > 0)
                rows.Clear();

            return rows;
        }
        private static string ShareCapitalCellText(object value, int columnIndex)
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            if (columnIndex >= 6 && columnIndex <= 8 && value is double)
                return ((double)value).ToString("0.###############", culture);
            return Convert.ToString(value, culture).Trim();
        }

        private static string NormalizeShareCapitalHeader(string value)
        {
            return System.Text.RegularExpressions.Regex.Replace(value.ToLowerInvariant(), "[^a-z]", "");
        }

        private static void ValidateShareCapitalText(string value, string label, int maxLength,
            bool required, List<string> errors)
        {
            if (required && value.Length == 0)
                errors.Add(label + " is required.");
            else if (value.Length > maxLength)
                errors.Add(label + " exceeds " + maxLength + " characters.");
        }

        internal int SaveExcel(long userId, DataTable rows, ExcelFormat format, long uploadId)
        {
            int createdBy = checked((int)userId);
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand(format.ProcedureName,
                    DBFactoryCommandType.PROCEDURE_COMMAND);
                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = createdBy;
                cmd.Parameters.Add("@UploadId", SqlDbType.BigInt).Value = uploadId;
                var parameter = cmd.Parameters.Add("@Rows", SqlDbType.Structured);
                parameter.TypeName = format.TableTypeName;
                parameter.Value = rows;

                DataTable result = objDBAccess.GetTable();
                if (result == null || result.Rows.Count != 1 || !result.Columns.Contains("InsertedCount")
                    || result.Rows[0].IsNull("InsertedCount"))
                {
                    throw new InvalidOperationException(
                        "The share capital save procedure must return one row with a non-null InsertedCount.");
                }
                return Convert.ToInt32(result.Rows[0]["InsertedCount"]);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal DataTable GetUploadHistory(string formatId, long userId, long offset, int take)
        {
            const string sql = @"
                SELECT a.UploadId, a.CreatedOn, a.FormatId, a.RowsCount,
                       a.IsSuccess, a.ErrorMessage, a.UploadedExcelName,
                       CAST(CASE WHEN NULLIF(a.UploadedExcel, '') IS NULL
                            THEN 0 ELSE 1 END AS bit) AS HasFile,
                       u.OfficerNameEn
                FROM dbo.KVSSAuditExcelUploadAttemptLog AS a
                LEFT JOIN dbo.Users AS u ON u.UserId = a.CreatedBy
                WHERE a.CreatedBy = @CreatedBy
                  AND (a.FormatId = @FormatId OR a.FormatId = @PreviousFormatId)
                ORDER BY a.UploadId DESC
                OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY;";

            try
            {
                objDBAccess.OpenConnection();
                using (SqlCommand cmd = objDBAccess.CreateCommand(sql, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = checked((int)userId);
                    cmd.Parameters.Add("@FormatId", SqlDbType.NVarChar, 100).Value = formatId;
                    cmd.Parameters.Add("@PreviousFormatId", SqlDbType.NVarChar, 100).Value =
                        formatId == LoanAndAdvanceToMemberFormatId.ToLowerInvariant()
                            ? (object)"loan-outstanding" : DBNull.Value;
                    cmd.Parameters.Add("@Offset", SqlDbType.BigInt).Value = offset;
                    cmd.Parameters.Add("@Take", SqlDbType.Int).Value = take;

                    using (var reader = cmd.ExecuteReader())
                    {
                        var result = new DataTable();
                        result.Load(reader);
                        return result;
                    }
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal DataTable GetUploadedRecords(long uploadId, long userId, long offset, int take)
        {
            const string findAttempt = @"
                SELECT FormatId
                FROM dbo.KVSSAuditExcelUploadAttemptLog
                WHERE UploadId = @UploadId AND CreatedBy = @CreatedBy AND IsSuccess = 1;";

            try
            {
                objDBAccess.OpenConnection();
                using (SqlCommand cmd = objDBAccess.CreateCommand(findAttempt, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@UploadId", SqlDbType.BigInt).Value = uploadId;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = checked((int)userId);

                    string formatId = Convert.ToString(cmd.ExecuteScalar());
                    string table;
                    string columns;
                    switch (formatId.ToLowerInvariant())
                    {
                        case PersonalExpensesFormatId:
                            table = "dbo.KVSSAuditShareCapitalPersonalExpencesDetails";
                            columns = "d.MembershipNo, d.MemberName, d.FatherHusbandName, d.[Address], d.MemberCategory, d.SharesHeld, d.FaceValue, d.TotalShareCapital, d.Remarks";
                            break;
                        case SocietiesStoresFormatId:
                            table = "dbo.KVSSAuditShareCapitalSocietiesStoresDetails";
                            columns = "d.MembershipNo, d.MemberName, d.TypeofSociety, d.[Address], d.MemberCategory, d.SharesHeld, d.FaceValue, d.Remarks";
                            break;
                        case MemberDepositsFormatId:
                            table = "dbo.KVSSAuditMemberDepositsDetails";
                            columns = "d.MembershipNo, d.MemberName, d.FatherHusbandName, d.[Address], d.TotalDeposit, d.Remarks";
                            break;
                        case "fixed-assets-and-equipment":
                            table = "dbo.KVSSAuditFixedAssetsandEquipmentDetails";
                            columns = "d.NameofArticle, d.FixAssestsType, d.DateofPurchase, d.SupplierNameAndBill, d.Quantity, d.Rateperunit, d.TotalCost, d.IssuedTo, d.CurrentCondition, d.Remarks";
                            break;
                        case "loan-and-advance-to-member":
                        case "loan-outstanding":
                            table = "dbo.KVSSAuditLoanOutstandingDetails";
                            columns = "d.MemberName, d.FatherHusbandName, d.MembershipNo, d.NatureOfLoanAdvance, d.DateOfAdvanceOutstanding, d.OutstandingPrincipal, d.OutstandingInterest, d.OverdueInterest, d.PeriodOfOverdue, d.Standard, d.SubStandard, d.DoubtfulI, d.DoubtfulII, d.DoubtfulIII, d.LossAsset";
                            break;
                        default:
                            return null;
                    }

                    // Only the fixed table and column mappings above are used in the SQL text.
                    cmd.CommandText = "SELECT d.ExcelRow, d.SerialNo, " + columns + " FROM " + table + @" AS d
                        INNER JOIN dbo.KVSSAuditExcelUploadAttemptLog AS a ON a.UploadId = d.UploadId
                        WHERE d.UploadId = @UploadId AND a.CreatedBy = @CreatedBy
                          AND a.IsSuccess = 1 AND a.FormatId = @FormatId
                        ORDER BY d.ExcelRow, d.SerialNo
                        OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY;";
                    cmd.Parameters.Add("@FormatId", SqlDbType.NVarChar, 100).Value = formatId;
                    cmd.Parameters.Add("@Offset", SqlDbType.BigInt).Value = offset;
                    cmd.Parameters.Add("@Take", SqlDbType.Int).Value = take;

                    using (var reader = cmd.ExecuteReader())
                    {
                        var result = new DataTable();
                        result.Load(reader);
                        return result;
                    }
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal string GetUploadedExcelPath(long uploadId, long userId)
        {
            const string sql = @"
                SELECT UploadedExcel
                FROM dbo.KVSSAuditExcelUploadAttemptLog
                WHERE UploadId = @UploadId AND CreatedBy = @CreatedBy;";

            try
            {
                objDBAccess.OpenConnection();
                using (SqlCommand cmd = objDBAccess.CreateCommand(sql, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@UploadId", SqlDbType.BigInt).Value = uploadId;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = checked((int)userId);
                    return Convert.ToString(cmd.ExecuteScalar());
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal long StartUploadAttempt(string formatId, long userId)
        {
            int createdBy = checked((int)userId);
            if (formatId != null && formatId.Length > 100)
                formatId = formatId.Substring(0, 100);

            const string sql = @"
                INSERT dbo.KVSSAuditExcelUploadAttemptLog
                    (CreatedBy, RowsCount, CreatedOn, FormatId, IsSuccess, ErrorMessage)
                OUTPUT INSERTED.UploadId
                VALUES (@CreatedBy, 0, GETDATE(), @FormatId, NULL, NULL);";

            try
            {
                objDBAccess.OpenConnection();
                using (SqlCommand cmd = objDBAccess.CreateCommand(sql, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = createdBy;
                    cmd.Parameters.Add("@FormatId", SqlDbType.NVarChar, 100).Value =
                        (object)formatId ?? DBNull.Value;
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException("The upload attempt did not return an UploadId.");
                    return Convert.ToInt64(result);
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal void MarkUploadFailed(long uploadId, string errorMessage)
        {
            const string sql = @"
                UPDATE dbo.KVSSAuditExcelUploadAttemptLog
                SET IsSuccess = 0, ErrorMessage = @ErrorMessage
                WHERE UploadId = @UploadId
                  AND IsSuccess IS NULL;";

            try
            {
                objDBAccess.OpenConnection();
                using (SqlCommand cmd = objDBAccess.CreateCommand(sql, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@UploadId", SqlDbType.BigInt).Value = uploadId;
                    cmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, -1).Value = errorMessage;
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        internal void SaveUploadedExcelPath(long uploadId, string relativePath, string uniqueFileName)
        {
            const string sql = @"UPDATE dbo.KVSSAuditExcelUploadAttemptLog SET UploadedExcel = @UploadedExcel,UploadedExcelName = @UploadedExcelName
        WHERE UploadId = @UploadId AND IsSuccess IS NULL;";

            try
            {
                objDBAccess.OpenConnection();

                using (SqlCommand cmd = objDBAccess.CreateCommand(
                    sql, DBFactoryCommandType.PROCEDURE_COMMAND))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.Add("@UploadId", SqlDbType.BigInt).Value = uploadId;
                    cmd.Parameters.Add("@UploadedExcel", SqlDbType.NVarChar, 2000).Value = relativePath;
                    cmd.Parameters.Add("@UploadedExcelName", SqlDbType.NVarChar, 2000).Value =
                        uniqueFileName;

                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException(
                            "Could not link the uploaded workbook to its attempt.");
                }
            }
            finally
            {
                objDBAccess.CloseConnection();
            }


        }

        public DataTable SaveKVSSAuditorAppointment(KVSSAuditorAppointmentModel model)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_SaveKVSSAuditorAppointRequest",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                cmd.Parameters.Add("@KVSSId", SqlDbType.Int)
                    .Value = model.KVSSId;

                cmd.Parameters.Add("@FinancialYear", SqlDbType.VarChar, 9)
                    .Value = model.FinancialYear;

                cmd.Parameters.Add("@IsEmpanelledCA", SqlDbType.Bit)
                    .Value = model.IsEmpanelledCA.Value;

                cmd.Parameters.Add("@IsFirm", SqlDbType.Bit)
                    .Value = model.IsFirm.HasValue
                        ? (object)(model.IsFirm.Value == 1)
                        : DBNull.Value;

                cmd.Parameters.Add("@DistrictId", SqlDbType.Int)
                    .Value = model.IsEmpanelledCA.Value && model.DistrictId.GetValueOrDefault() > 0
                        ? (object)model.DistrictId.Value
                        : DBNull.Value;

                cmd.Parameters.Add("@AuditorId", SqlDbType.BigInt)
                    .Value = (object)model.AuditorId ?? DBNull.Value;

                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int)
                    .Value = model.CreatedBy;

                dt = objDBAccess.GetTable();

                return dt;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

    }

    public class KVSSAuditorAppointmentModel
    {
        public int KVSSId { get; set; }

        public string FinancialYear { get; set; }

        public bool? IsEmpanelledCA { get; set; }

        public int? IsFirm { get; set; }

        public int? DistrictId { get; set; }

        public long? AuditorId { get; set; }

        public int CreatedBy { get; set; }
    }


}
