using Cooperative.Controllers;
using Cooperative.DBConnector;
using Newtonsoft.Json;
using PdfSharp.Pdf.Content.Objects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static iTextSharp.text.pdf.AcroFields;
namespace Cooperative.Models
{
    public class KPIModel
    {
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
        private DataTable dt;

        public KPIModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        public KPIModel()
        {
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

        //old (Running Live)
        //public int SaveKPIResult(List<KPIResultModel> model)
        //{
        //    int Result = 0;
        //    UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

        //    try
        //    {
        //        objDBAccess.OpenConnection();

        //        foreach (var item in model)
        //        {
        //            SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveSAKPIResult", DBFactoryCommandType.PROCEDURE_COMMAND);
        //            objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.VARCHAR, item.KPIFor);
        //            //objDBAccess.AddParameterToCommand("@FY", DBFactoryParameterType.VARCHAR, item.FY);
        //            objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, item.Month);
        //            objDBAccess.AddParameterToCommand("@ResionId", DBFactoryParameterType.Int, item.ResionId);
        //            //old
        //            //objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, item.OfficeId);
        //            objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, item.KPIFor == "PACS" ? _LoggedInUser.GccId : item.OfficeId);
        //            objDBAccess.AddParameterToCommand("@KPIIndicatorsId", DBFactoryParameterType.Int, item.KPIIndicatorsId);
        //            objDBAccess.AddParameterToCommand("@Target", DBFactoryParameterType.Float, item.KPIIndicatorsTarget);
        //            objDBAccess.AddParameterToCommand("@CCBId", DBFactoryParameterType.Int, item.CCBId);
        //            objDBAccess.AddParameterToCommand("@KPI_MarksId", DBFactoryParameterType.Int, item.KPI_MarksId);
        //            objDBAccess.AddParameterToCommand("@Achievement", DBFactoryParameterType.Float, item.KPIIndicatorsAchievement);
        //            objDBAccess.AddParameterToCommand("@ProgressPercentage", DBFactoryParameterType.Float, item.ProgressPercentage);
        //            objDBAccess.AddParameterToCommand("@WeightedMarks", DBFactoryParameterType.Float, item.WeightedMarks);
        //            objDBAccess.AddParameterToCommand("@MarksObtained", DBFactoryParameterType.Float, item.MarksObtained);
        //            objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _LoggedInUser.UserId);
        //            objDBAccess.AddParameterToCommand("@UserRoleMappingDepId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
        //            //local
        //            objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 1 || _LoggedInUser.RoleId == 10235) ? item.PLDBId : _LoggedInUser.PLDBId);
        //            //live
        //            //objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 10235) ? item.PLDBId : _LoggedInUser.PLDBId);

        //            objDBAccess.ExecuteCommand();
        //            Result++;
        //        }
        //        //Result = 1;   
        //    }
        //    catch (Exception ex)
        //    {
        //        objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "KPIModel", FunctionName = "SaveKPIResult" }, ex);
        //        Result = 0;
        //    }
        //    finally
        //    {
        //        objDBAccess.CloseConnection();
        //    }

        //    return Result;
        //}


        //New
        public int SaveKPIResult(List<KPIResultModel> model, bool isDevelopment = false)
        {
            int Result = 0;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                foreach (var item in model)
                {
                    SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveSAKPIResult", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.VARCHAR, item.KPIFor);
                    //objDBAccess.AddParameterToCommand("@FY", DBFactoryParameterType.VARCHAR, item.FY);
                    objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, item.Month);
                    objDBAccess.AddParameterToCommand("@ResionId", DBFactoryParameterType.Int, item.ResionId);
                    //old
                    //objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, item.OfficeId);
                    objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, item.OfficeId);
                    objDBAccess.AddParameterToCommand("@KPIIndicatorsId", DBFactoryParameterType.Int, item.KPIIndicatorsId);
                    objDBAccess.AddParameterToCommand("@Target", DBFactoryParameterType.Float, item.KPIIndicatorsTarget);
                    objDBAccess.AddParameterToCommand("@CCBId", DBFactoryParameterType.Int, item.CCBId);
                    objDBAccess.AddParameterToCommand("@SocietyID", DBFactoryParameterType.Int, item.SocietyID);
                    objDBAccess.AddParameterToCommand("@KPI_MarksId", DBFactoryParameterType.Int, item.KPI_MarksId);
                    objDBAccess.AddParameterToCommand("@Achievement", DBFactoryParameterType.Float, item.KPIIndicatorsAchievement);
                    objDBAccess.AddParameterToCommand("@ProgressPercentage", DBFactoryParameterType.Float, item.ProgressPercentage);
                    objDBAccess.AddParameterToCommand("@WeightedMarks", DBFactoryParameterType.Float, item.WeightedMarks);
                    objDBAccess.AddParameterToCommand("@MarksObtained", DBFactoryParameterType.Float, item.MarksObtained);
                    objDBAccess.AddParameterToCommand("@IncrementPercentage", DBFactoryParameterType.Float, item.IncrementPercentage);
                    objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _LoggedInUser.UserId);
                    objDBAccess.AddParameterToCommand("@UserRoleMappingDepId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                    objDBAccess.AddParameterToCommand("@OtherText", DBFactoryParameterType.NVarchar, item.OtherText);
                    objDBAccess.AddParameterToCommand("@ProfitLossType", DBFactoryParameterType.NVarchar, item.ProfitLossType);
                    //local
                    if (isDevelopment) { objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 1 || _LoggedInUser.RoleId == 10235) ? item.PLDBId : _LoggedInUser.PLDBId); }
                    else
                    { objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 10235) ? item.PLDBId : _LoggedInUser.PLDBId); }

                    if (item.KPIFor == "PACS")
                    {
                        objDBAccess.AddParameterToCommand("@CCBDistrictId", DBFactoryParameterType.Int, item.CCBDistrictId);
                        objDBAccess.AddParameterToCommand("@CCBName", DBFactoryParameterType.NVarchar, item.CCBName);
                        objDBAccess.AddParameterToCommand("@CCBDistrictName", DBFactoryParameterType.NVarchar, item.CCBDistrictName);
                        objDBAccess.AddParameterToCommand("@CCBBranchName", DBFactoryParameterType.NVarchar, item.CCBBranchName);
                        objDBAccess.AddParameterToCommand("@PacsManagerName", DBFactoryParameterType.NVarchar, item.PacsManagerName);
                        objDBAccess.AddParameterToCommand("@PacsName", DBFactoryParameterType.NVarchar, item.PacsName);
                        objDBAccess.AddParameterToCommand("@PacsRegistrationNo", DBFactoryParameterType.NVarchar, item.PacsRegistrationNo);
                        objDBAccess.AddParameterToCommand("@KCCLoanDisbursedAmt", DBFactoryParameterType.VARCHAR, item.KCCLoanDisbursedAmt);
                        objDBAccess.AddParameterToCommand("@AgricultureTrunOver", DBFactoryParameterType.VARCHAR, item.AgricultureTrunOver);
                        objDBAccess.AddParameterToCommand("@OtherActivitiesTurnOver", DBFactoryParameterType.VARCHAR, item.OtherActivitiesTurnOver);
                        objDBAccess.AddParameterToCommand("@MembershipPreviousInd", DBFactoryParameterType.Int, item.MembershipPrevious);
                        objDBAccess.AddParameterToCommand("@MembershipCurrentInd", DBFactoryParameterType.Int, item.MembershipCurrent);
                        objDBAccess.AddParameterToCommand("@SharePreviousInd", DBFactoryParameterType.Int, item.ShareCapitalPrevious);
                        objDBAccess.AddParameterToCommand("@ShareCurrentInd", DBFactoryParameterType.Int, item.ShareCapitalCurrent);
                        objDBAccess.AddParameterToCommand("@selectOptionAnyOther1", DBFactoryParameterType.Bit, item.selectOptionAnyOther1);
                        objDBAccess.AddParameterToCommand("@selectOptionAnyOther2", DBFactoryParameterType.Bit, item.selectOptionAnyOther2);

                        if (item.KPIIndicatorsId == 86)
                        {
                            string dyanamicDateFormat = "";
                            dyanamicDateFormat = item.DynamicDate.HasValue ? item.DynamicDate.Value.ToString("yyyy-MM-dd") : null;
                            objDBAccess.AddParameterToCommand("@DynamicDate", DBFactoryParameterType.VARCHAR, dyanamicDateFormat);
                        }
                        if (item.KPIIndicatorsId == 57)
                        {
                            objDBAccess.AddParameterToCommand("@ProfitFinancialid", DBFactoryParameterType.Int, item.ProfitFinancialid ?? 0);
                        }
                        if (item.KPIIndicatorsId == 68)
                        {
                            objDBAccess.AddParameterToCommand("@AGMFinancialId", DBFactoryParameterType.Int, item.AGMFinancialId ?? 0);
                        }
                        objDBAccess.AddParameterToCommand("@PacsBranchId", DBFactoryParameterType.Int, item.PacsBranchId ?? 0);
                        objDBAccess.AddParameterToCommand("@PacsId", DBFactoryParameterType.Int, item.PacsId ?? 0);
                        objDBAccess.AddParameterToCommand("@DepositAmount", DBFactoryParameterType.Float, item.DepositAmount);
                        objDBAccess.AddParameterToCommand("@KCCRecoveryAmount", DBFactoryParameterType.Float, item.KCCRecoveryAmount);
                        objDBAccess.AddParameterToCommand("@GCCRecoveryAmount", DBFactoryParameterType.Float, item.GCCRecoveryAmount);
                        objDBAccess.AddParameterToCommand("@LoanRecoveryAmount", DBFactoryParameterType.Float, item.LoanRecoveryAmount);
                        objDBAccess.AddParameterToCommand("@NoGodown", DBFactoryParameterType.Int, item.NoGodown);
                        objDBAccess.AddParameterToCommand("@ProfitLastYearAmount", DBFactoryParameterType.Float, item.ProfitLastYearAmount);
                        objDBAccess.AddParameterToCommand("@OtherThanKccLoanDisAmount", DBFactoryParameterType.Float, item.OtherThanKccLoanDisAmount);

                        if (item.KPIIndicatorsId == 66)
                        {
                            string auditcompletedateformat = "";
                            auditcompletedateformat = item.AuditCompleteDate.HasValue ? item.AuditCompleteDate.Value.ToString("yyyy-MM-dd") : null;
                            objDBAccess.AddParameterToCommand("@AuditCompleteDate", DBFactoryParameterType.VARCHAR, auditcompletedateformat);
                        }

                        if (item.KPIIndicatorsId == 69)
                        {
                            string BODMeetingdateformat = "";
                            BODMeetingdateformat = item.BODMeetingDate.HasValue ? item.BODMeetingDate.Value.ToString("yyyy-MM-dd") : null;
                            objDBAccess.AddParameterToCommand("@BODMeetingDate", DBFactoryParameterType.VARCHAR, BODMeetingdateformat);
                        }

                        if (item.KPIIndicatorsId == 68)
                        {
                            string AGMConvenedDateformat = "";
                            AGMConvenedDateformat = item.AGMConvenedDate.HasValue ? item.AGMConvenedDate.Value.ToString("yyyy-MM-dd") : null;
                            objDBAccess.AddParameterToCommand("@AGMConvenedDate", DBFactoryParameterType.VARCHAR, AGMConvenedDateformat);
                        }

                        string godownCapacityJson = null;

                        if (item.KPIFor == "PACS" && item.KPIIndicatorsId == 52)
                        {
                            godownCapacityJson = string.IsNullOrWhiteSpace(item.GodownCapacityJson) ? "[]" : item.GodownCapacityJson;
                        }

                        objDBAccess.AddParameterToCommand("@GodownCapacityJson", DBFactoryParameterType.NVarchar, godownCapacityJson);
                        objDBAccess.AddParameterToCommand("@TotalGodownCapacity", DBFactoryParameterType.Float, item.KPIFor == "PACS" && item.KPIIndicatorsId == 52 ? item.TotalGodownCapacity : null);
                        objDBAccess.AddParameterToCommand("@OtherActivitiesJson", DBFactoryParameterType.NVarchar, item.KPIIndicatorsId == 83 ? item.OtherActivitiesJson : null);
                        objDBAccess.AddParameterToCommand("@StatusId", DBFactoryParameterType.Int, item.StatusId);
                    }

                    objDBAccess.AddParameterToCommand("@UnitResionId", DBFactoryParameterType.NVarchar, item.UnitResionId);
                    objDBAccess.AddParameterToCommand("@ActId", DBFactoryParameterType.NVarchar, item.ActId);
                    objDBAccess.AddParameterToCommand("@MembershipDifference", DBFactoryParameterType.Float, item.MembershipDifference);
                    objDBAccess.AddParameterToCommand("@ShareCapitalDifference", DBFactoryParameterType.Float, item.ShareCapitalDifference);
                    objDBAccess.AddParameterToCommand("@TotalLoaneeMember", DBFactoryParameterType.Int, item.TotalLoaneeMember);
                    objDBAccess.AddParameterToCommand("@DCCCBId", DBFactoryParameterType.Int, _LoggedInUser.RoleId == 10228 ? item.DCCCBId : _LoggedInUser.RoleId == 10224 ? _LoggedInUser.GccId : 0);
                    objDBAccess.AddParameterToCommand("@CCBBranchId", DBFactoryParameterType.Int, _LoggedInUser.RoleId == 10224 ? item.CCBBranchId : _LoggedInUser.RoleId == 10226 ? _LoggedInUser.GccId : 0);
                    objDBAccess.AddParameterToCommand("@IsApplicable", DBFactoryParameterType.Bit, item.IsApplicable);


                    objDBAccess.ExecuteCommand();
                    Result++;
                }
                //Result = 1;   
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "KPIModel", FunctionName = "SaveKPIResult" }, ex);
                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }

        public DataTable GetPacsKPIDetails(string financialYear)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetPacsTable", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPacsKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }



        public DataTable GetBhandarKPIDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetBhandarTable", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetBhandarKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetPLDBKPIDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetpldbTable", DBFactoryCommandType.PROCEDURE_COMMAND);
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



        public DataTable SocietyListWithDepartmentUser(SocietyRegistrationEntity Obj)
        {
            dt.Clear();
            try
            {
                string WhereClause = " and 1=1 " + Obj.WhereClause;

                if (Obj != null && Obj.SSOID != null)
                    WhereClause += Obj.SSOID.Length > 0 ? (WhereClause = " and SSOID ='" + Obj.SSOID + "'") : "";

                if (Obj.SocietyIDEnc != null && Obj.UserType == "K")
                {
                    WhereClause += Obj.SocietyIDEnc.Length > 0 ? (WhereClause = " and Societies.[SocietyID] =cast( Dbo.Decrypt('" + Obj.SocietyIDEnc + "')as int) ") : "";
                }

                WhereClause += Obj.ActId > 0 ? (WhereClause = " and [Societies].ActId =" + Obj.ActId + "") : "";
                WhereClause += Obj.SocietyTypeId > 0 ? (WhereClause = " and Societies.[SocietyTypeId] =" + Obj.SocietyTypeId + "") : "";
                WhereClause += Obj.ClassId > 0 ? (WhereClause = " and Societies.[ClassId] =" + Obj.ClassId + "") : "";

                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("KPI_SocietyList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, Obj.SSOID);
                objDBAccess.AddParameterToCommand("@CurrentPacsId", DBFactoryParameterType.NVarchar, Obj.CurrentPacsId);
                objDBAccess.AddParameterToCommand("@UserRoleDepMappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "SocietyListWithDepartmentUser(SocietyRegistrationEntity Obj)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;

        }

        public DataTable GetKPIAllDetails(string FY = "", int officeId = 0, int? pldbId = 0, int month = 0, string kpiFor = "", int DistrictId = 0, bool isDevelopment = false, int resionId = 0, string UnitResionId = "", int LoanBankId = 0 , int CCBBranchId = 0)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetKPIResult", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@FY", DBFactoryParameterType.VARCHAR, FY);
                objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, officeId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                //local
                if (isDevelopment) { objDBAccess.AddParameterToCommand("@PldbId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 1 || _LoggedInUser.RoleId == 10235) ? pldbId : _LoggedInUser.PLDBId); }
                else { objDBAccess.AddParameterToCommand("@PldbId", DBFactoryParameterType.Int, (_LoggedInUser.RoleId == 10235) ? pldbId : _LoggedInUser.PLDBId); }
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.NVarchar, DistrictId);
                objDBAccess.AddParameterToCommand("@ResionId", DBFactoryParameterType.NVarchar, resionId);
                objDBAccess.AddParameterToCommand("@UnitResionId", DBFactoryParameterType.NVarchar, UnitResionId);
                objDBAccess.AddParameterToCommand("@DivisionId", DBFactoryParameterType.NVarchar, _LoggedInUser.DivisionId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@CCBId", DBFactoryParameterType.Int, _LoggedInUser.RoleId == 10228 ? LoanBankId : _LoggedInUser.RoleId == 10224 ? _LoggedInUser.GccId : 0);
                objDBAccess.AddParameterToCommand("@DCCBBranchId", DBFactoryParameterType.Int, _LoggedInUser.RoleId == 10224 ? CCBBranchId : _LoggedInUser.RoleId == 10226 ? _LoggedInUser.GccId : 0);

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

        public DataTable GetKPIValidationDate(string kpiFor)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetKPIValidationDate", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetKPIValidationDate(string kpiFor)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetUserDetailsBySSO()
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetUserDetailsPLDBBySSO", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSO_ID", DBFactoryParameterType.VARCHAR, _LoggedInUser.SSOID);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, _LoggedInUser.PLDBId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetUserDetailsBySSO(string SSOID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetDivisionKPIStatus()
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetDivisionKPIStatus", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserRoleMappingDepId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetDivisionKPIStatus()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetPLDBWiseAllDetails(int? pldbId, int month, string kpiFor)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetKPIResultByPLDB", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@PldbId", DBFactoryParameterType.Int, pldbId);
                //  objDBAccess.AddParameterToCommand("@OfficeId", DBFactoryParameterType.Int, officeId);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPLDBWiseAllDetails(int month, string kpiFor)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable CheckPLDBAdminLock(int pldbId, int month, string kpiFor)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_CheckPLDBAdminLock", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, pldbId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "CheckPLDBAdminLock(int pldbId, int month, string kpiFor)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetPLDBKPIResult(int pldbId, int month, string kpiFor)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetPLDBKPIResult", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, pldbId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPLDBKPIResult(int pldbId, int month, string kpiFor)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetPLDBKPIArea()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetPLDBKPIArea", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPLDBKPIArea()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetPLDBKPIResult(string kpiFor, int month, string fy, int kpiAreaId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetPLDBKPIAresWiseResult", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, kpiFor);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                //objDBAccess.AddParameterToCommand("@PLDBId", DBFactoryParameterType.Int, pldbId);
                objDBAccess.AddParameterToCommand("@FY", DBFactoryParameterType.NVarchar, fy);
                objDBAccess.AddParameterToCommand("@KPIAreaId", DBFactoryParameterType.Int, kpiAreaId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPLDBKPIResult(string kpiFor, int month, int pldbId, string fy, int kpiAreaId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }
        public DataSet GetDetailsByPacs(string actionType = "")
        {
            DataSet ds = new DataSet();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetDetailsByPacs", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, actionType);
                objDBAccess.AddParameterToCommand("@GCCId", DBFactoryParameterType.BigInt, _LoggedInUser.GccId);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetDetailsByPacs(string actionType)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }

        public DataTable GetUnitOfficeKPIDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetUnitOfficeKPITable", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetUnitOfficeKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetUnitOfficeKPIArea()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetUnitOfficeKPIArea", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetUnitOfficeKPIArea()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetUnitOfficeKPIReport(int month, string fy, int kpiAreaId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetUnitOfficeKPIReport", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@FY", DBFactoryParameterType.NVarchar, fy);
                objDBAccess.AddParameterToCommand("@KPIAreaId", DBFactoryParameterType.Int, kpiAreaId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetUnitOfficeKPIReport(int month, string fy, int kpiAreaId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataSet GetKPIFormExpiryDetails(string requireFor = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetKPIName", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "Validate");
                objDBAccess.AddParameterToCommand("@RequireFor", DBFactoryParameterType.NVarchar, requireFor);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.KPIModel",
                    FunctionName = "GetKPIFormExpiryDetails()"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }


        public DataSet InsertUpdateKpiValidate(KPIMasterModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_KPIMasterValidate", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.VARCHAR, model.Id > 0 ? "Update" : "Save");
                objDBAccess.AddParameterToCommand("@Id", DBFactoryParameterType.Int, model.Id);
                objDBAccess.AddParameterToCommand("@KPIRequireFor", DBFactoryParameterType.NVarchar, model.KPIRequireFor);
                objDBAccess.AddParameterToCommand("@ValidateEntryDate", DBFactoryParameterType.Int, model.ValidateEntryDate);
                objDBAccess.AddParameterToCommand("@ValidateEntryTime", DBFactoryParameterType.Int, model.ValidateEntryTime);
                objDBAccess.ExecuteCommand();
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "KPIModel",
                    FunctionName = "InsertUpdateKpiValidate"
                }, ex);

                return ds;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataTable GetPacsListByBranch(int branchId = 0)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetBranchPACSList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@BranchId", DBFactoryParameterType.Int, branchId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPacsKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable ApprovePacsKPI(int pacsId, int branchId, int month)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_ApprovePacsKPI", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@PacsId", DBFactoryParameterType.Int, pacsId);
                objDBAccess.AddParameterToCommand("@BranchId", DBFactoryParameterType.Int, branchId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "ApprovePacsKPI()" }, ex); throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable RevertPacsKPI(int pacsId, int branchId, int month, string revertRemark)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_RevertPacsKPI", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@PacsId", DBFactoryParameterType.Int, pacsId);
                objDBAccess.AddParameterToCommand("@BranchId", DBFactoryParameterType.Int, branchId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@RevertRemark", DBFactoryParameterType.NVarchar, revertRemark);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "RevertPacsKPI()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable GetDCCBKPIDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetDCCBTable", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetDCCBKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetDCCBBranchKPIDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetDCCBBranchTable", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetDCCBBranchKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetBranchListByMD(int CCBId = 0)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetBranchListMD", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@CCBId", DBFactoryParameterType.Int, CCBId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetPacsKPIDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

    }
}