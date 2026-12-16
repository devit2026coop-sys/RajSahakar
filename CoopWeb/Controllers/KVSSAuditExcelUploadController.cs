using CoopDAL;
using Cooperative.DBConnector;
using Cooperative.Filters;
using Cooperative.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace Cooperative.Controllers
{
    [Error]
    [LogActionFilter]
    [CustomAuthentication]
    public class KVSSAuditExcelUploadController : BaseController
    {
        private const int MaxExcelFileSize = 3 * 1024 * 1024;
        private const string UploadedExcelFolder = "~/App_Data/KVSSAuditExcelUploads";
        private const string LegacyUploadedExcelFolder = "~/Content/KVSSAuditExcelFormats/UploadedExcel";

        private const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        AuditorModel _auditorService = new AuditorModel(new FileLogger());

        [HttpGet]
        public ActionResult ShareCapitalPersonalExpences(int TabId = 14)
        {
            if (!(Session[SessionIdentity.Admin] is UserEntity))
                return new HttpStatusCodeResult(401);


            ViewBag.SelectedTabId = TabId;
            ViewBag.AccountTabs = _auditorService.GetAuditorTabsList("AUDITOR", "ShareCapitalPersonalExpences");
            return View();
        }

        [HttpGet]
        public ActionResult KVSSAuditorAppointment(int TabId = 20)
        {
            if (!(Session[SessionIdentity.Admin] is UserEntity))
                return new HttpStatusCodeResult(401);


            ViewBag.SelectedTabId = TabId;
            ViewBag.AccountTabs = _auditorService.GetAuditorTabsList("AUDITOR", "KVSSAuditorAppointment");
            return View();
        }

        [HttpGet]
        public ActionResult DownloadExcelTemplate(string formatId)
        {
            if (!(Session[SessionIdentity.Admin] is UserEntity))
                return new HttpStatusCodeResult(401);

            var format = KVSSAuditExcelUpload.FindFormat(formatId);

            if (format == null)
                return HttpNotFound("Excel format was not found.");

            string fileName = format.TemplateFileName;
            string path = Server.MapPath(
                "~/Content/KVSSAuditExcelFormats/" + fileName);

            if (!System.IO.File.Exists(path))
                return HttpNotFound("Excel template file was not found.");

            return File(path, ExcelContentType, fileName);
        }

        [HttpGet]
        public ActionResult DownloadFixedAssetsandEquipmentExcelTemplate(string formatId)
        {
            if (!(Session[SessionIdentity.Admin] is UserEntity))
                return new HttpStatusCodeResult(401);

            var format = KVSSAuditExcelUpload.FindFormat(formatId);

            if (format == null)
                return HttpNotFound("Excel format was not found.");

            string fileName = format.TemplateFileName;
            string path = Server.MapPath(
                "~/Content/KVSSAuditExcelFormats/" + fileName);

            if (!System.IO.File.Exists(path))
                return HttpNotFound("Excel template file was not found.");

            return File(path, ExcelContentType, fileName);
        }

        [HttpGet]
        public ActionResult DownloadLoanandAdvancetoMemberExcelTemplate(string formatId)
        {
            if (!(Session[SessionIdentity.Admin] is UserEntity))
                return new HttpStatusCodeResult(401);

            var format = KVSSAuditExcelUpload.FindFormat(formatId);

            if (format == null)
                return HttpNotFound("Excel format was not found.");

            string fileName = format.TemplateFileName;
            string path = Server.MapPath(
                "~/Content/KVSSAuditExcelFormats/" + fileName);

            if (!System.IO.File.Exists(path))
                return HttpNotFound("Excel template file was not found.");

            return File(path, ExcelContentType, fileName);
        }

        [HttpGet]
        public ActionResult DownloadShareCapitalPersonalExpencesTemplate()
        {
            return DownloadExcelTemplate(
                KVSSAuditExcelUpload.PersonalExpensesFormatId);
        }

        [HttpGet]
        public ActionResult DownloadShareCapitalSocietiesStoresTemplate()
        {
            return DownloadExcelTemplate(
                KVSSAuditExcelUpload.SocietiesStoresFormatId);
        }


        [HttpGet]
        public ActionResult DownloadMemberDepositsTemplate()
        {
            return DownloadExcelTemplate(KVSSAuditExcelUpload.MemberDepositsFormatId);
        }

        [HttpGet]
        public ActionResult GetUploadHistory(string formatId, int page = 1)
        {
            Response.Cache.SetNoStore();

            var user = Session[SessionIdentity.Admin] as UserEntity;
            if (user == null)
                return new HttpStatusCodeResult(401);

            formatId = (formatId ?? "").Trim().ToLowerInvariant();
            if (page < 1 || KVSSAuditExcelUpload.FindFormat(formatId) == null)
                return new HttpStatusCodeResult(400);

            const int pageSize = 20;
            long offset = ((long)page - 1) * pageSize;
            DataTable records = new KVSSAuditExcelUpload()
                .GetUploadHistory(formatId, user.UserId, offset, pageSize + 1);

            var items = new List<object>();
            for (int i = 0; i < Math.Min(records.Rows.Count, pageSize); i++)
            {
                DataRow row = records.Rows[i];
                long uploadId = Convert.ToInt64(row["UploadId"]);
                bool hasFile = Convert.ToBoolean(row["HasFile"]);
                bool? isSuccess = row.IsNull("IsSuccess")
                    ? (bool?)null : Convert.ToBoolean(row["IsSuccess"]);

                items.Add(new
                {
                    UploadId = uploadId.ToString(CultureInfo.InvariantCulture),
                    OfficerName = Convert.ToString(row["OfficerNameEn"]),
                    FormatId = Convert.ToString(row["FormatId"]),
                    CreatedOn = row.IsNull("CreatedOn") ? "" : Convert.ToDateTime(row["CreatedOn"])
                        .ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                    RowsCount = row.IsNull("RowsCount") ? 0 : Convert.ToInt32(row["RowsCount"]),
                    IsSuccess = isSuccess,
                    ErrorMessage = Convert.ToString(row["ErrorMessage"]),
                    FileName = Convert.ToString(row["UploadedExcelName"]),
                    DownloadUrl = hasFile
                        ? Url.Action("DownloadUploadedExcel", "KVSSAuditExcelUpload", new { uploadId })
                        : null
                });
            }

            var result = Json(new { Items = items, HasNextPage = records.Rows.Count > pageSize },
                JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = int.MaxValue;
            return result;
        }

        [HttpGet]
        public ActionResult GetUploadedRecords(long uploadId, int page = 1)
        {
            Response.Cache.SetNoStore();

            var user = Session[SessionIdentity.Admin] as UserEntity;
            if (user == null)
                return new HttpStatusCodeResult(401);

            if (uploadId <= 0 || page < 1)
                return new HttpStatusCodeResult(400);

            const int pageSize = 25;
            DataTable records = new KVSSAuditExcelUpload().GetUploadedRecords(
                uploadId, user.UserId, ((long)page - 1) * pageSize, pageSize + 1);

            if (records == null)
                return HttpNotFound();

            var columns = new List<string>();
            foreach (DataColumn column in records.Columns)
                columns.Add(column.ColumnName);

            var items = new List<string[]>();
            for (int rowIndex = 0; rowIndex < Math.Min(records.Rows.Count, pageSize); rowIndex++)
            {
                DataRow row = records.Rows[rowIndex];
                var values = new string[columns.Count];
                for (int i = 0; i < values.Length; i++)
                {
                    object value = row[i];
                    values[i] = value is DateTime
                        ? ((DateTime)value).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
                        : Convert.ToString(value, CultureInfo.InvariantCulture);
                }

                items.Add(values);
            }

            return Json(new { Columns = columns, Items = items, HasNextPage = records.Rows.Count > pageSize },
                JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult DownloadUploadedExcel(long uploadId)
        {
            Response.Cache.SetNoStore();

            var user = Session[SessionIdentity.Admin] as UserEntity;
            if (user == null)
                return new HttpStatusCodeResult(401);

            if (uploadId <= 0)
                return HttpNotFound();

            string path = new KVSSAuditExcelUpload().GetUploadedExcelPath(uploadId, user.UserId);
            int lastSlash = path.LastIndexOf('/');
            if (lastSlash < 0)
                return HttpNotFound();

            string folder = path.Substring(0, lastSlash);
            string fileName = path.Substring(lastSlash + 1);
            if ((!string.Equals(folder, UploadedExcelFolder, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(folder, LegacyUploadedExcelFolder, StringComparison.OrdinalIgnoreCase))
                || !System.Text.RegularExpressions.Regex.IsMatch(
                    fileName, @"\A[a-zA-Z0-9_-]+\.xlsx\z",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                return HttpNotFound();
            }

            string physicalPath = Path.Combine(Server.MapPath(folder), fileName);
            if (!System.IO.File.Exists(physicalPath))
                return HttpNotFound();

            return File(physicalPath, ExcelContentType, fileName);
        }

        [HttpPost]
        public JsonResult UploadShareCapitalPersonalExpencesExcel(
            HttpPostedFileBase excelFile)
        {
            return UploadExcel(
                KVSSAuditExcelUpload.PersonalExpensesFormatId, excelFile);
        }

        [HttpPost]
        public JsonResult UploadShareCapitalSocietiesStoresExcel(
            HttpPostedFileBase excelFile)
        {
            return UploadExcel(
                KVSSAuditExcelUpload.SocietiesStoresFormatId, excelFile);
        }

        [HttpPost]
        public JsonResult UploadExcel(string formatId, HttpPostedFileBase excelFile)
        {
            long? uploadId = null;
            string errorMessage = null;

            try
            {
                var user = Session[SessionIdentity.Admin] as UserEntity;

                if (user == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Session expired. Login again."
                    });
                }

                var cookie = Request.Cookies[
                    System.Web.Helpers.AntiForgeryConfig.CookieName];

                System.Web.Helpers.AntiForgery.Validate(
                    cookie == null ? null : cookie.Value,
                    Request.Headers["RequestVerificationToken"]);

                formatId = formatId == null
                    ? null
                    : formatId.ToLowerInvariant();

                uploadId = new KVSSAuditExcelUpload()
                    .StartUploadAttempt(formatId, user.UserId);

                if (excelFile == null || excelFile.ContentLength <= 0
                    || excelFile.ContentLength > MaxExcelFileSize
                    || !string.Equals(
                        Path.GetExtension(excelFile.FileName),
                        ".xlsx",
                        StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Select an .xlsx file up to 3 MB.";
                    return Json(new { Success = false, Message = errorMessage });
                }

                var format = KVSSAuditExcelUpload.FindFormat(formatId);

                if (format == null)
                {
                    errorMessage = "Select a valid Excel format.";
                    return Json(new { Success = false, Message = errorMessage });
                }

                string physicalFolder = Server.MapPath(UploadedExcelFolder);
                Directory.CreateDirectory(physicalFolder);

                string uniqueFileName =
                    uploadId.Value.ToString(CultureInfo.InvariantCulture)
                //+ "_" + Guid.NewGuid().ToString("N") + ".xlsx";
                + "_" + formatId + "_" + System.DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
                //System.DateTime.Now.ToString("ddMMyyyyhhmmtt")
                string physicalPath = Path.Combine(physicalFolder, uniqueFileName);
                string relativePath = UploadedExcelFolder + "/" + uniqueFileName;

                // Publish the final file only after the full workbook is written.
                string temporaryPath = physicalPath + ".tmp";

                try
                {
                    using (var destination = new FileStream(
                        temporaryPath, FileMode.CreateNew,
                        FileAccess.Write, FileShare.None))
                    {
                        excelFile.InputStream.CopyTo(destination);
                    }

                    System.IO.File.Move(temporaryPath, physicalPath);
                }
                finally
                {
                    try
                    {
                        System.IO.File.Delete(temporaryPath);
                    }
                    catch (IOException cleanupException)
                    {
                        Trace.TraceWarning(
                            "Excel upload {0}: temporary file cleanup failed. {1}",
                            uploadId.Value, cleanupException.GetType().Name);
                    }
                    catch (UnauthorizedAccessException cleanupException)
                    {
                        Trace.TraceWarning(
                            "Excel upload {0}: temporary file cleanup failed. {1}",
                            uploadId.Value, cleanupException.GetType().Name);
                    }
                }

                new KVSSAuditExcelUpload().SaveUploadedExcelPath(
                    uploadId.Value, relativePath, uniqueFileName);

                List<string> errors;
                DataTable rows;

                using (var workbook = System.IO.File.OpenRead(physicalPath))
                {
                    rows = KVSSAuditExcelUpload.ReadExcel(
                        workbook, format, out errors);
                }

                if (errors.Count > 0)
                {
                    errorMessage = string.Join(Environment.NewLine, errors);

                    return Json(new
                    {
                        Success = false,
                        Message = "Correct the Excel errors and upload again.",
                        Errors = errors
                    });
                }

                int count = new KVSSAuditExcelUpload().SaveExcel(
                    user.UserId, rows, format, uploadId.Value);

                return Json(new
                {
                    Success = true,
                    InsertedCount = count,
                    Message = count + " record(s) uploaded."
                });
            }
            catch (HttpAntiForgeryException)
            {
                return Json(new
                {
                    Success = false,
                    Message = "Security token expired. Refresh the page."
                });
            }
            catch (SqlException ex) when (ex.Number == 51002
                || ex.Number == 2601 || ex.Number == 2627)
            {
                errorMessage = "SQL " + ex.Number + " - " + ex.Message;

                return Json(new
                {
                    Success = false,
                    Message = ex.Number == 51002
                        ? ex.Message
                        : "Duplicate membership number. No rows were saved."
                });
            }
            catch (Exception ex)
            {
                errorMessage = ex.GetType().Name + " - " + ex.Message;
                Trace.TraceError(
                    "Excel upload {0} failed. Error={1}",
                    uploadId, ex.GetType().Name);

                return Json(new
                {
                    Success = false,
                    Message = "Upload could not be confirmed. Check the saved records before retrying."
                });
            }
            finally
            {
                if (uploadId.HasValue && errorMessage != null)
                {
                    try
                    {
                        new KVSSAuditExcelUpload().MarkUploadFailed(
                            uploadId.Value, errorMessage);
                    }
                    catch (Exception logException)
                    {
                        Trace.TraceError(
                            "Could not finalize failed Excel upload {0}. Error={1}",
                            uploadId.Value, logException.GetType().Name);
                    }
                }
            }
        }
    }
}
