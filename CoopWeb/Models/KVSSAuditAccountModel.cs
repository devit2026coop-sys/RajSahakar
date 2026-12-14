using Cooperative.DBConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Cooperative.Controllers;
using Newtonsoft.Json;
using static iTextSharp.text.pdf.AcroFields;

namespace Cooperative.Models
{
    public class KVSSAuditAccountModel
    {
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
        private DataTable dt;
        [Key]

        public long Id { get; set; }

        // Financial Year
        public string FY { get; set; }

        // Month
        public int Month { get; set; }

        public int DistrictId { get; set; }
        // Office
        public int? OfficeId { get; set; }

        // 1. Committee Type
        public int CommitteeTypeId { get; set; }

        // 2. Total Committees
        public int? TotalCommittees { get; set; }

        // 3. Total Allotment Department
        public int? TotalAllotmentDepartment { get; set; }

        // 4. Total Allotment CA
        public int? TotalAllotmentCA { get; set; }

        // 5. Balance Allocation
        public int? balanceAllocation { get; set; }

        // 6. Last Month Department
        public int? AllotmentDepartmentLastMonth { get; set; }

        // 7. Last Month CA
        public int? AllotmentCALastMonth { get; set; }

        // 8. Current Month Department
        public int? AllotmentDepartmentInMonth { get; set; }

        // 9. Current Month CA
        public int? AllotmentCAInMonth { get; set; }
        // 21. KPI Indicators


        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        //
        public class KVSSAuditAccountHeaderModel
        {
            public long EntryId { get; set; }
            public int SocietyId { get; set; }
            public string FinancialYear { get; set; }
            public int KVSSAuditAccountId { get; set; }
            public int TabId { get; set; }
            public string EntryStatus { get; set; }
        }

        public class KVSSAuditAccountParticularModel
        {
            public int ParticularId { get; set; }
            public int KVSSAuditAccountId { get; set; }
            public int TabId { get; set; }
            public int? ParentParticularId { get; set; }

            public string ParticularNameHindi { get; set; }
            public string ParticularNameEnglish { get; set; }

            public string EntrySide { get; set; }
            public int DisplayOrder { get; set; }

            public bool IsAmountApplicable { get; set; }
            public bool IsBreakupAllowed { get; set; }
            public bool IsCalculated { get; set; }
            public bool IsActive { get; set; }

            public long DetailId { get; set; }
            public decimal Amount { get; set; }
            public decimal PreviousYearAmount { get; set; }
        }

        public class KVSSAuditAccountBreakupModel
        {
            public long BreakupId { get; set; }
            public long DetailId { get; set; }
            public int ParticularId { get; set; }

            public string BreakupName { get; set; }
            public decimal Amount { get; set; }
        }

        public class KVSSAuditAccountResponseModel
        {
            public KVSSAuditAccountHeaderModel Header { get; set; }

            public List<KVSSAuditAccountParticularModel> Particulars
            { get; set; }

            public List<KVSSAuditAccountBreakupModel> Breakups
            { get; set; }
        }
        //
        public KVSSAuditAccountModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        public KVSSAuditAccountModel()
        {
            objDBAccess = new DBFactoryMSSQL();

        }


        public DataTable GetAuditCommiteeDetails(string selectedDate, string financialYear, int districtId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_AuditMprCommitteeBackYear", DBFactoryCommandType.PROCEDURE_COMMAND);
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate);
                cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                cmd.Parameters.AddWithValue("@DistrictId", districtId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPLDBKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }





        public int SaveAuditResult(List<AuditorNewModel> model)
        {
            int Result = 0;

            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null || model == null || model.Count == 0)
            {
                return 0;
            }

            try
            {
                objDBAccess.OpenConnection();

                foreach (var item in model)
                {
                    // Financial Year Validation
                    if (string.IsNullOrWhiteSpace(item.FY))
                        throw new Exception("Financial Year is required.");

                    // Month Validation
                    if (item.Month <= 0 || item.Month > 12)
                        throw new Exception("Valid Month is required.");

                    // Committee Type Validation
                    if (item.CommitteeTypeId <= 0)
                        throw new Exception("Committee Type is required.");

                    SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditMprCommitteeBackYear", DBFactoryCommandType.PROCEDURE_COMMAND);

                    // 1. Financial Year
                    objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, item.FY);

                    // 2. Month
                    objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, item.Month);

                    objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, _LoggedInUser.DistrictId);

                    // 3. Office
                    objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, 0);

                    // 4. Committee Type
                    objDBAccess.AddParameterToCommand("@CommitteeTypeId", DBFactoryParameterType.Int, item.CommitteeTypeId);

                    // 5. Total Committees
                    objDBAccess.AddParameterToCommand("@TotalCommittees", DBFactoryParameterType.Int, (object)item.TotalCommittees ?? DBNull.Value);

                    // 6. Total Allotment Department
                    objDBAccess.AddParameterToCommand("@TotalAllotmentDepartment", DBFactoryParameterType.Int, (object)item.TotalAllotmentDepartment ?? DBNull.Value);

                    // 7. Total Allotment CA
                    objDBAccess.AddParameterToCommand("@TotalAllotmentCA", DBFactoryParameterType.Int, (object)item.TotalAllotmentCA ?? DBNull.Value);

                    // 8. Balance Allocation
                    objDBAccess.AddParameterToCommand("@balanceAllocation", DBFactoryParameterType.Int, (object)item.balanceAllocation ?? DBNull.Value);

                    // 9. Last Month Department
                    objDBAccess.AddParameterToCommand("@AllotmentDepartmentLastMonth", DBFactoryParameterType.Int, (object)item.AllotmentDepartmentLastMonth ?? DBNull.Value);

                    // 10. Last Month CA
                    objDBAccess.AddParameterToCommand("@AllotmentCALastMonth", DBFactoryParameterType.Int, (object)item.AllotmentCALastMonth ?? DBNull.Value);

                    // 11. Current Month Department
                    objDBAccess.AddParameterToCommand("@AllotmentDepartmentInMonth", DBFactoryParameterType.Int, (object)item.AllotmentDepartmentInMonth ?? DBNull.Value);

                    // 12. Current Month CA
                    objDBAccess.AddParameterToCommand("@AllotmentCAInMonth", DBFactoryParameterType.Int, (object)item.AllotmentCAInMonth ?? DBNull.Value);

                    // 13. Created By
                    objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _LoggedInUser.UserId);

                    // 14. User Role Department Mapping
                    objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);

                    // 15. Role ID
                    objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);

                    // Execute Stored Procedure
                    objDBAccess.ExecuteCommand();

                    Result++;
                }
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditorNewModel", FunctionName = "SaveAuditResult" }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return Result;
        }

        public class KVSSDepreciationSaveRequest
        {
            public int SocietyId { get; set; }
            public string FinancialYear { get; set; }
            public string SaveMode { get; set; }
            public List<KVSSDepreciationSaveRow> Rows { get; set; }
        }

        public class KVSSDepreciationSaveRow
        {
            public int AssetId { get; set; }
            public decimal OpeningWDV { get; set; }
            public decimal AdditionsFull { get; set; }
            public decimal AdditionsHalf { get; set; }
            public decimal Sales { get; set; }
        }

        public DataTable SaveDepreciationSchedule( 
    int SocietyId,
    string FinancialYear,
    List<KVSSDepreciationSaveRow> Rows)
        {
            UserEntity _LoggedInUser = (UserEntity)
                System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null)
            {
                return new DataTable();
            }

            if (Rows == null || Rows.Count == 0)
            {
                return new DataTable();
            }

            try
            {
                // Prepare DataTable for Table Valued Parameter

                DataTable dtRows = new DataTable();

                dtRows.Columns.Add("AssetId", typeof(int));
                dtRows.Columns.Add("OpeningWDV", typeof(decimal));
                dtRows.Columns.Add("AdditionsFull", typeof(decimal));
                dtRows.Columns.Add("AdditionsHalf", typeof(decimal));
                dtRows.Columns.Add("Sales", typeof(decimal));

                foreach (var item in Rows)
                {
                    dtRows.Rows.Add(
                        item.AssetId,
                        item.OpeningWDV,
                        item.AdditionsFull,
                        item.AdditionsHalf,
                        item.Sales
                    );
                }

                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_SaveKVSSDepreciationSchedule",
                    DBFactoryCommandType.PROCEDURE_COMMAND
                );

                objDBAccess.AddParameterToCommand(
                    "@SocietyId",
                    DBFactoryParameterType.Int,
                    SocietyId
                );

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.NVarchar,
                    FinancialYear
                );

                objDBAccess.AddParameterToCommand(
                    "@CreatedBy",
                    DBFactoryParameterType.Int,
                    _LoggedInUser.UserId
                );

                // Pass Table Valued Parameter

                SqlParameter rowsParameter = cmd.Parameters.Add(
                    "@Rows",
                    SqlDbType.Structured
                );

                rowsParameter.TypeName =
                    "dbo.KVSSDepreciationScheduleRows";

                rowsParameter.Value = dtRows;

                return objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.KVSSAuditAccountModel",
                    FunctionName = "SaveDepreciationSchedule"
                }, ex);

                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataTable GetDepreciationSchedule(int SocietyId, string FinancialYear)
        {
            DataTable dt1 = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand();

                objDBAccess.OpenConnection();

                cmd = objDBAccess.CreateCommand(
                    "USP_GetKVSSDepreciationSchedule",
                    DBFactoryCommandType.PROCEDURE_COMMAND
                );

                objDBAccess.AddParameterToCommand(
                    "@SocietyId",
                    DBFactoryParameterType.Int,
                    SocietyId
                );

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.NVarchar,
                    FinancialYear
                );

                dt1 = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName =
                            "Cooperative.Models.KVSSAuditAccountModel",

                        FunctionName =
                            "DataTable GetDepreciationSchedule"
                    },
                    ex
                );

                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt1;
        }

        public DataTable GetAuditAllDetails(int officeId, int month, int DistrictId, bool isDevelopment = false, int resionId = 0, int DivisionId = 0)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditMprCommitteeBackYear", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, officeId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                //local
                //if (isDevelopment) { objDBAccess.AddParameterToCommand("@PldbId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 1 || _LoggedInUser.RoleId == 10235) ? pldbId : _LoggedInUser.PLDBId); }
                //else { objDBAccess.AddParameterToCommand("@PldbId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 10235) ? pldbId : _LoggedInUser.PLDBId); }
                //objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.NVarchar, DistrictId);
                objDBAccess.AddParameterToCommand("@ResionId", DBFactoryParameterType.NVarchar, resionId);
                objDBAccess.AddParameterToCommand("@DivisionId", DBFactoryParameterType.NVarchar, DivisionId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetKPIDetails(int officeId, int month, string kpiFor)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetUserDetailsAuditBySSO()
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetUserDetailsAuditBySSO", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSO_ID", DBFactoryParameterType.VARCHAR, _LoggedInUser.SSOID);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorNewModel", FunctionName = "GetUserDetailsBySSO(string SSOID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetAuditorCurrentYearFormNew(string selectedDate, string financialYear, int districtId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetDataAuditorCurrentYearFormNew", DBFactoryCommandType.PROCEDURE_COMMAND);
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate);
                cmd.Parameters.AddWithValue("@FinancialYear", financialYear);
                cmd.Parameters.AddWithValue("@DistrictId", districtId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditorModel", FunctionName = "GetAuditorCurrentYearFormNew" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }



        // Add these NESTED classes inside your existing Cooperative.Models.KVSSAuditAccountModel class.
        // Existing GetAccount models remain unchanged.
        public class KVSSAccountSaveRequest
        {
            public long EntryId { get; set; }
            public int SocietyId { get; set; }
            public string FinancialYear { get; set; }
            public int KVSSAuditAccountId { get; set; }
            public string SaveMode { get; set; }
            public List<KVSSAccountSaveDetail> Details { get; set; }
            public List<KVSSAccountSaveBreakup> Breakups { get; set; }
        }
        public class KVSSAccountSaveDetail
        {
            public int ParticularId { get; set; }
            public decimal Amount { get; set; }
        }
        public class KVSSAccountSaveBreakup
        {
            public long BreakupId { get; set; }
            public int ParticularId { get; set; }
            public string BreakupName { get; set; }
            public decimal Amount { get; set; }
        }


    }
}