using CoopDAL;
using Cooperative.Controllers;
using Cooperative.Controllers;
using Cooperative.DBConnector;
using FactoryAndBoiler.Payment;
using Newtonsoft.Json;
using Newtonsoft.Json;
using sun.security.util;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Cooperative.Controllers;
using Newtonsoft.Json;
using sun.security.util;
using System.Linq;

namespace Cooperative.Models
{
    public class AuditorModel
    {
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
        private DataTable dt;
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

        [Key]
        public int TemplateId { get; set; }

        [Column(TypeName = "nvarchar"), Required(AllowEmptyStrings = false, ErrorMessage = "Template Heading English - Required")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [StringLength(100, ErrorMessage = "Template Heading English - Max 100 characters allowed")]
        public string TemplateHeadingEN { get; set; }
        [Column(TypeName = "nvarchar"), Required(AllowEmptyStrings = false, ErrorMessage = "Template Heading Hindi - Required")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [StringLength(100, ErrorMessage = "Template Heading Hindi - Max 100 characters allowed")]
        public string TemplateHeadingHI { get; set; }

        [Column(TypeName = "nvarchar"), Required(AllowEmptyStrings = false, ErrorMessage = "Template Body English - Required")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string TemplateBodyEN { get; set; }

        [Column(TypeName = "nvarchar"), Required(AllowEmptyStrings = false, ErrorMessage = "Template Body Hindi - Required")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string TemplateBodyHI { get; set; }

        public string TemplateType { get; set; }
        public int IsActive { get; set; }
        public string WhereClause { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdationDate { get; set; }
        public long CreatedBy { get; set; }
        public Int64 UpdatedBy { get; set; }
        public string CreatedIP { get; set; }
        public string UpdatedIP { get; set; }

        public AuditorModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        public AuditorModel()
        {
            objDBAccess = new DBFactoryMSSQL();

        }

        public int AddSmsFormat()
        {
            int Result = 0;
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("InsertSmsTemplate", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@TemplateId", DBFactoryParameterType.BigInt, TemplateId);
                objDBAccess.AddParameterToCommand("@TemplateHeadingEN", DBFactoryParameterType.NVarchar, TemplateHeadingEN);
                objDBAccess.AddParameterToCommand("@TemplateHeadingHI", DBFactoryParameterType.NVarchar, TemplateHeadingHI);
                objDBAccess.AddParameterToCommand("@TemplateBodyEN", DBFactoryParameterType.NVarchar, TemplateBodyEN);
                objDBAccess.AddParameterToCommand("@TemplateBodyHI", DBFactoryParameterType.NVarchar, TemplateBodyHI);
                objDBAccess.AddParameterToCommand("@TemplateType", DBFactoryParameterType.NVarchar, "S");
                objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, IsActive);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.BigInt, CreatedBy);
                objDBAccess.AddParameterToCommand("@UpdatedBy", DBFactoryParameterType.BigInt, UpdatedBy);
                objDBAccess.AddParameterToCommand("@CreatedIP", DBFactoryParameterType.NVarchar, CreatedIP);
                objDBAccess.AddParameterToCommand("@UpdatedIP", DBFactoryParameterType.NVarchar, UpdatedIP);

                Result = objDBAccess.ExecuteCommand();
            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.SmsformatModel", FunctionName = "AddSmsFormat()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }




        public DataTable GetAllAuditor(string WhereClause = "")
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("GetSocietyAuditorAssigments", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@WhereClause", DBFactoryParameterType.NVarchar, !string.IsNullOrEmpty(WhereClause) ? WhereClause : string.Empty);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetAllAuditor(string WhereClause = '')" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }

            return dt;
        }


        public DataTable GetAuditUplodedDocument(string Id)
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("AuditDocumentList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Id", DBFactoryParameterType.Int, int.Parse(Id));
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "AuditDocumentList(string Id = '')" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }


        public DataSet GetSocietyAuditDataByFinYearId(string SocietyIdENC, string FinYearId)
        {
            dt.Clear();

            DataSet dset = new DataSet();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetSocietyAuditDataByFinYearId", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyIdENC", DBFactoryParameterType.NVarchar, SocietyIdENC);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.Int, int.Parse(FinYearId));
                dset = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetSocietyAuditDataByFinYearId(string SocietyIdENC, string FinYearId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dset;
        }

        public DataTable CentralCategoryListForAudit(int LevelID)
        {
            dt.Clear();

            DataSet dset = new DataSet();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("CentralCategoryListForAudit", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@LevelID", DBFactoryParameterType.Int, LevelID);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "CentralCategoryListForAudit()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }

        public DataTable GetSocietyAuditDataByRoleFinYearId(ref DataPagingModel Details, int FinYearId)
        {
            dt.Clear();
            string whereCase = "";
            DataTable dset = new DataTable();
            try
            {

                string actId = Details.SearchParameter.Where(x => x.Key == "ActId").Select(x => x.Value).FirstOrDefault();

                whereCase += " and Societies.ActId in (select item from dbo.SplitString('" + actId + "',','))";

                string searchText = Details.SearchParameter.Where(x => x.Key == "SearchText").Select(x => x.Value).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.TrimEnd().TrimStart();
                    //whereCase += " and (Act.ActNameEn like N'%" + searchText + "%' or Act.ActNameHi like N'%" + searchText + "%' or Societies.[RegistrationNo] like N'%" + searchText + "%' or SocietyName like N'%" + searchText + "%' or ST.TypeameEng  like N'%" + searchText + "%' or ST.TypeNameHin  like N'%" + searchText + "%' or ClassNameEn  like N'%" + searchText + "%' or ClassNameHi  like N'%" + searchText + "%' or SubClassNameEn  like N'%" + searchText + "%' or SubClassNameHi  like N'%" + searchText + "%' or SubClassNameHi  like N'%" + searchText + "%' or SubmitStatus  like N'%" + searchText + "%' or SSOID  like N'%" + searchText + "%' or convert(nvarchar,[RegistrationDate], 103)  like N'%" + searchText + "%')";
                }



                if (Details.SearchParameter.Where(x => x.Key == "IsCCS" && x.Value == "1").Any())
                {

                    whereCase += " and Societies.ClassId= 9 And Societies.subclassid=20 ";
                }

                objDBAccess.OpenConnection();
                SqlCommand cmd = new SqlCommand();
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];




                if (Details.PageNumber == 1)
                {
                    cmd = objDBAccess.CreateCommand("SocietyListForDepartmentAudit", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@LevelId", DBFactoryParameterType.NVarchar, _LoggedInUser.LevelId);
                    objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.NVarchar, _LoggedInUser.RoleId);
                    objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.Int, FinYearId);
                    objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, _LoggedInUser.DistrictId);
                    objDBAccess.AddParameterToCommand("@DivisionId", DBFactoryParameterType.Int, _LoggedInUser.DivisionId);
                    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                    objDBAccess.AddParameterToCommand("@WhereClause", DBFactoryParameterType.NVarchar, whereCase);
                    objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, searchText);
                    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                }

                cmd = objDBAccess.CreateCommand("SocietyListForDepartmentAudit", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@LevelId", DBFactoryParameterType.NVarchar, _LoggedInUser.LevelId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.NVarchar, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.Int, FinYearId);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, _LoggedInUser.DistrictId);
                objDBAccess.AddParameterToCommand("@DivisionId", DBFactoryParameterType.Int, _LoggedInUser.DivisionId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereClause", DBFactoryParameterType.NVarchar, whereCase);
                objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, searchText);
                dset = objDBAccess.GetTable();

                // objDBAccess.OpenConnection();
                // cmd = objDBAccess.CreateCommand("SocietyListForDepartmentAudit", DBFactoryCommandType.PROCEDURE_COMMAND);
                //// objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.NVarchar, UserId);
                // objDBAccess.AddParameterToCommand("@LevelId", DBFactoryParameterType.NVarchar, LevelId);
                // objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.NVarchar, RoleId);              
                // objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.Int, FinYearId);
                // objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, DistrictId);
                // objDBAccess.AddParameterToCommand("@DivisionId", DBFactoryParameterType.Int, DivisionId);
                // objDBAccess.AddParameterToCommand("@WhereClause", DBFactoryParameterType.NVarchar, "  ");
                // dset = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetSocietyAuditDataByRoleFinYearId(int RoleId, long UserId, int LevelId, int FinYearId,int DistrictId, int DivisionId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dset;
        }




        public int AddAuditorRequest(AuditorRequestEntity obj)
        {
            int Result = 0;
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("InsertAuditorRequestData", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@AuditorId", DBFactoryParameterType.BigInt, obj.AuditorId);
                objDBAccess.AddParameterToCommand("@FirmName", DBFactoryParameterType.NVarchar, obj.FirmName);
                objDBAccess.AddParameterToCommand("@IsFirm", DBFactoryParameterType.Int, obj.IsFirm);
                objDBAccess.AddParameterToCommand("@FirmTypeId", DBFactoryParameterType.Int, obj.FirmType);
                objDBAccess.AddParameterToCommand("@FirmAddress", DBFactoryParameterType.NVarchar, obj.FirmAddress);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, obj.DistrictId);
                objDBAccess.AddParameterToCommand("@StateId", DBFactoryParameterType.Int, obj.StateId);
                objDBAccess.AddParameterToCommand("@PINCode", DBFactoryParameterType.NVarchar, obj.FirmPinCode);
                objDBAccess.AddParameterToCommand("@ICFAIRegistrationNo", DBFactoryParameterType.NVarchar, obj.ICFAIRegistrationNo);
                objDBAccess.AddParameterToCommand("@RegistrationDate", DBFactoryParameterType.Date, obj.RegistrationDate);
                objDBAccess.AddParameterToCommand("@MobileNo", DBFactoryParameterType.NVarchar, obj.MobileNo);
                objDBAccess.AddParameterToCommand("@PhoneNo", DBFactoryParameterType.NVarchar, obj.PhoneNo);
                objDBAccess.AddParameterToCommand("@NoOfPartners", DBFactoryParameterType.Int, obj.NoOfPartners);
                objDBAccess.AddParameterToCommand("@BranchAddress", DBFactoryParameterType.NVarchar, obj.BranchAddress);
                objDBAccess.AddParameterToCommand("@RBIPanelUniqueCode", DBFactoryParameterType.NVarchar, obj.RBIPanelUniqueCode);
                objDBAccess.AddParameterToCommand("@EnrollmentNo", DBFactoryParameterType.NVarchar, obj.EnrollmentNo);
                objDBAccess.AddParameterToCommand("@BranchPinCode", DBFactoryParameterType.NVarchar, obj.BranchPinCode);
                objDBAccess.AddParameterToCommand("@SSO_ID", DBFactoryParameterType.NVarchar, obj.SSO_ID);
                objDBAccess.AddParameterToCommand("@CreatedIP", DBFactoryParameterType.NVarchar, Controllers.COMMON_FUNCTION.GetIpAddress());
                objDBAccess.AddParameterToCommand("@UpdatedIP", DBFactoryParameterType.NVarchar, Controllers.COMMON_FUNCTION.GetIpAddress());
                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MenuModel", FunctionName = "AddMenu(MenuEntity objMenu)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }

        public DataTable GetAuditorList(string WhereClause = "")
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("GetAuditorList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@WhereClause", DBFactoryParameterType.NVarchar, !string.IsNullOrEmpty(WhereClause) ? WhereClause : string.Empty);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetAllAuditor(string WhereClause = '')" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }

            return dt;
        }

        public DataTable GetHouseAuditReport(string Year, string DistrictId)
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetHouseAuditList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@FYearId", DBFactoryParameterType.Int, Year);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, DistrictId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetHouseAuditReport(string Year, string DistrictId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }
        public DataTable GetNotHouseAuditReport(string Year, string DistrictId, string SaveStatus)
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetNotHouseAuditList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@FYearId", DBFactoryParameterType.Int, Year);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, DistrictId);
                objDBAccess.AddParameterToCommand("@SaveStatus", DBFactoryParameterType.Int, SaveStatus);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetNotHouseAuditReport(string Year, string DistrictId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }

        public DataTable GetAuditYearList()
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("AuditYearList", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetAuditYearList()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }
        public DataTable GetSocietyListAssignedToAuditor(string SSO_ID, string FYearId)
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("SocietyListAssignedToAuditor", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSO_ID", DBFactoryParameterType.NVarchar, SSO_ID);
                objDBAccess.AddParameterToCommand("@FYearId", DBFactoryParameterType.Int, FYearId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetSocietyListAssignedToAuditor(string SSO_ID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }


        public DataTable GetSocietyListAssignedToAuditorReport()
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetSocietyListAssignedToAuditorReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetSocietyListAssignedToAuditorReport(string SSO_ID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }


        public DataTable SocietyListAssignedToAuditorReport(ref DataPagingModel Details, int? CountId, string FIN_YEAR_NAME, string DistrictId, bool isExport = false, int Month = 0, string IsEmpanelledCA = "", string AuditBy = "", int SocietyTypeId = 0)
        {

            DataTable resultDt = new DataTable();
            resultDt.Clear();
            try
            {
                string whereCase = " ";
                string searchstr = " ";
                if (Details.SearchParameter.Count > 0)
                {

                    //var type = Details.SearchParameter.Where(x => x.Key == "FilterType").Select(x => x.Value).FirstOrDefault();

                    var fromDate = Details.SearchParameter.Where(x => x.Key == "FromDate").Select(x => x.Value).FirstOrDefault();
                    var toDate = Details.SearchParameter.Where(x => x.Key == "ToDate").Select(x => x.Value).FirstOrDefault();
                    string whereDate = @" and   convert(date,created_date,111) ";
                    if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (!string.IsNullOrWhiteSpace(fromDate) && string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = fDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        string fDate = tDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }


                    foreach (var x in Details.SearchParameter.Where(x => x.Key != "FromDate" && x.Key != "ToDate" && x.Key != "serachText"))
                    {
                        if (x.Key == "SearchText")
                        {
                            searchstr = x.Value;
                        }
                        else
                        {
                            string key = x.Key;
                            whereCase += " and " + key + "='" + x.Value + "'";
                        }
                    }

                    if (Details.SearchParameter.Where(x => x.Key == "serachText").Any())
                    {
                        string Value = Details.SearchParameter.Where(x => x.Key == "serachText").Select(x => x.Value).FirstOrDefault();
                        whereCase += "and (FIN_YEAR_NAME like '%" + Value + "%' or DISTRICT_ENG like '%" + Value + "%' or DISTRICT_MANGAL  like '%" + Value + "%' or SocietyName  like '%" + Value + "%' or ActNameEn  like '%" + Value + "%' or  ActNameHi like '%" + Value + "%')";
                    }


                }
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();


                //if (Details.PageNumber == 100)
                //{
                //    cmd = objDBAccess.CreateCommand("SocietyListAssignedToAuditorReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                //    objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                //    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                //    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                //    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                //    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                //    objDBAccess.AddParameterToCommand("@CountId", DBFactoryParameterType.Int, CountId);
                //    objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME);
                //    objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);

                //    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                //}

                //if (Details.IsAllRecords)
                //{
                //    Details.PageSize = Details.TotalRecords;
                //}


                cmd = objDBAccess.CreateCommand("SocietyListAssignedToAuditorReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                //objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                //objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, isExport == true ? 5000000 : Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, isExport == true ? 1 : Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                objDBAccess.AddParameterToCommand("@searchstr", DBFactoryParameterType.NVarchar, searchstr);

                objDBAccess.AddParameterToCommand("@CountId", DBFactoryParameterType.Int, CountId);
                objDBAccess.AddParameterToCommand("@IsExport", DBFactoryParameterType.Bit, isExport);

                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);

                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, Month); //20-6-2025
                objDBAccess.AddParameterToCommand("@IsEmpanelledCA", DBFactoryParameterType.NVarchar, IsEmpanelledCA);//20-6-2025
                objDBAccess.AddParameterToCommand("@AuditBy", DBFactoryParameterType.NVarchar, AuditBy);
                objDBAccess.AddParameterToCommand("@SocietyType", DBFactoryParameterType.Int, SocietyTypeId);

                resultDt = objDBAccess.GetTable();
                //if (resultDt != null)
                //    Details.TotalRecords = Convert.ToInt32(resultDt.Rows[0]["TotalRecords"]);
                //else Details.TotalRecords = 0;
                Details.TotalRecords = (resultDt != null && resultDt.Rows.Count > 0) ? Convert.ToInt32(resultDt.Rows[0]["TotalRecords"]) : 0;

            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyListAssignedToAuditorReport(ref DataPagingModel Details)" }, ex);

            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }

        public DataTable SocietyListAssignedToAuditorById(string SocietyIdEnc = "")
        {

            DataTable resultDt = new DataTable();
            resultDt.Clear();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();

                cmd = objDBAccess.CreateCommand("p_SocietyListAssignedToAuditorById", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyIdEnc", DBFactoryParameterType.VARCHAR, SocietyIdEnc);
                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyListAssignedToAuditorReport(string SocietyIdEnc)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }
        public DataTable SocietyListAssignedToAuditorReport_OLD(ref DataPagingModel Details, int? CountId, string FIN_YEAR_NAME, string DistrictId)
        {

            DataTable resultDt = new DataTable();
            resultDt.Clear();
            try
            {
                string whereCase = " ";

                if (Details.SearchParameter.Count > 0)
                {

                    var type = Details.SearchParameter.Where(x => x.Key == "FilterType").Select(x => x.Value).FirstOrDefault();


                    var fromDate = Details.SearchParameter.Where(x => x.Key == "FromDate").Select(x => x.Value).FirstOrDefault();
                    var toDate = Details.SearchParameter.Where(x => x.Key == "ToDate").Select(x => x.Value).FirstOrDefault();
                    string whereDate = @" and   convert(date,created_date,111) ";
                    if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (!string.IsNullOrWhiteSpace(fromDate) && string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = fDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        string fDate = tDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }

                    foreach (var x in Details.SearchParameter.Where(x => x.Key != "FromDate" && x.Key != "ToDate" && x.Key != "serachText"))
                    {
                        string key = x.Key;
                        whereCase += " and " + key + "='" + x.Value + "'";
                    }

                    if (Details.SearchParameter.Where(x => x.Key == "serachText").Any())
                    {
                        string Value = Details.SearchParameter.Where(x => x.Key == "serachText").Select(x => x.Value).FirstOrDefault();
                        whereCase += "and (FIN_YEAR_NAME like '%" + Value + "%' or DISTRICT_ENG like '%" + Value + "%' or DISTRICT_MANGAL  like '%" + Value + "%' or SocietyName  like '%" + Value + "%' or ActNameEn  like '%" + Value + "%' or  ActNameHi like '%" + Value + "%')";
                    }


                }
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                if (Details.PageNumber == 100)
                {
                    cmd = objDBAccess.CreateCommand("SocietyListAssignedToAuditorReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                    objDBAccess.AddParameterToCommand("@CountId", DBFactoryParameterType.Int, CountId);
                    objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME);
                    objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);

                    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                }

                if (Details.IsAllRecords)
                {
                    Details.PageSize = Details.TotalRecords;
                }

                cmd = objDBAccess.CreateCommand("SocietyListAssignedToAuditorReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                objDBAccess.AddParameterToCommand("@CountId", DBFactoryParameterType.Int, CountId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);

                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyListAssignedToAuditorReport(ref DataPagingModel Details)" }, ex);

            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }


        public DataTable GetRegistartionAmountReport(ref DataPagingModel Details, int MapId)
        {

            DataTable resultDt = new DataTable();
            try
            {
                string whereCase = " ";

                if (Details.SearchParameter.Count > 0)
                {

                    var type = Details.SearchParameter.Where(x => x.Key == "FilterType").Select(x => x.Value).FirstOrDefault();

                    var fromDate = Details.SearchParameter.Where(x => x.Key == "FromDate").Select(x => x.Value).FirstOrDefault();
                    var toDate = Details.SearchParameter.Where(x => x.Key == "ToDate").Select(x => x.Value).FirstOrDefault();
                    string whereDate = @" and   convert(date,created_date,111) ";
                    if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (!string.IsNullOrWhiteSpace(fromDate) && string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = fDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        string fDate = tDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }

                    foreach (var x in Details.SearchParameter.Where(x => x.Key != "FromDate" && x.Key != "ToDate" && x.Key != "serachText"))
                    {
                        string key = x.Key;
                        whereCase += " and " + key + "='" + x.Value + "'";
                    }




                }
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                //if (Details.PageNumber == 1)
                //{
                //    cmd = objDBAccess.CreateCommand("GetRegistartionAmountReport", DBFactoryCommandType.PROCEDURE_COMMAND);                
                //    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                //    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                //    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                //    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                //    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                //}

                //if (Details.IsAllRecords)
                //{
                //    Details.PageSize = Details.TotalRecords;
                //}

                cmd = objDBAccess.CreateCommand("GetRegistartionAmountReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MapId", DBFactoryParameterType.Int, MapId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable GetRigistrationAmountReport(ref DataPagingModel Details)" }, ex);

            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }

        public DataTable GetRegistrationAmountSocietyDetails(ref DataPagingModel Details, int MapId)
        {

            DataTable resultDt = new DataTable();
            try
            {
                string whereCase = " ";

                if (Details.SearchParameter.Count > 0)
                {

                    var type = Details.SearchParameter.Where(x => x.Key == "FilterType").Select(x => x.Value).FirstOrDefault();

                    var fromDate = Details.SearchParameter.Where(x => x.Key == "FromDate").Select(x => x.Value).FirstOrDefault();
                    var toDate = Details.SearchParameter.Where(x => x.Key == "ToDate").Select(x => x.Value).FirstOrDefault();
                    string whereDate = @" and   convert(date,created_date,111) ";
                    if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (!string.IsNullOrWhiteSpace(fromDate) && string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = fDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        string fDate = tDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }

                    foreach (var x in Details.SearchParameter.Where(x => x.Key != "FromDate" && x.Key != "ToDate" && x.Key != "serachText"))
                    {
                        string key = x.Key;
                        whereCase += " and " + key + "='" + x.Value + "'";
                    }




                }
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                //if (Details.PageNumber == 1)
                //{
                //    cmd = objDBAccess.CreateCommand("GetRegistartionAmountReport", DBFactoryCommandType.PROCEDURE_COMMAND);                
                //    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                //    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                //    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                //    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                //    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                //}

                //if (Details.IsAllRecords)
                //{
                //    Details.PageSize = Details.TotalRecords;
                //}

                cmd = objDBAccess.CreateCommand("GetRegistrationAmountSocietyDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MapId", DBFactoryParameterType.Int, MapId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable GetRigistrationAmountReport(ref DataPagingModel Details)" }, ex);

            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }



        public DataTable GetSocietyLisSocietyAuditDocumentUploadReport()
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetSocietyLisSocietyAuditDocumentUploadReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetSocietyLisSocietyAuditDocumentUploadReport(string SSO_ID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }

        public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)
        {

            DataTable resultDt = new DataTable();
            try
            {
                string whereCase = " ";

                if (Details.SearchParameter.Count > 0)
                {

                    var type = Details.SearchParameter.Where(x => x.Key == "FilterType").Select(x => x.Value).FirstOrDefault();


                    var fromDate = Details.SearchParameter.Where(x => x.Key == "FromDate").Select(x => x.Value).FirstOrDefault();
                    var toDate = Details.SearchParameter.Where(x => x.Key == "ToDate").Select(x => x.Value).FirstOrDefault();
                    string whereDate = @" and   convert(date,created_date,111) ";
                    if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (!string.IsNullOrWhiteSpace(fromDate) && string.IsNullOrWhiteSpace(toDate))
                    {
                        string fDate = fromDate.Split('/')[2] + "-" + fromDate.Split('/')[1] + "-" + fromDate.Split('/')[0];
                        string tDate = fDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }
                    else if (string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
                    {
                        string tDate = toDate.Split('/')[2] + "-" + toDate.Split('/')[1] + "-" + toDate.Split('/')[0];
                        string fDate = tDate;
                        whereCase += whereDate + " between '" + fDate + "' and '" + tDate + "'";
                    }

                    foreach (var x in Details.SearchParameter.Where(x => x.Key != "FromDate" && x.Key != "ToDate" && x.Key != "serachText"))
                    {
                        string key = x.Key;
                        whereCase += " and " + key + "=" + x.Value + "";
                    }

                    if (Details.SearchParameter.Where(x => x.Key == "serachText").Any())
                    {
                        string Value = Details.SearchParameter.Where(x => x.Key == "serachText").Select(x => x.Value).FirstOrDefault();
                        whereCase += "and (FIN_YEAR_NAME like '%" + Value + "%' or SocietyName  like '%" + Value + "%' or ActNameEn  like '%" + Value + "%' or  ActNameHi like '%" + Value + "%')";
                    }


                }
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                if (Details.PageNumber == 1)
                {
                    cmd = objDBAccess.CreateCommand("SocietyAuditDocumentUploadReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());

                }

                if (Details.IsAllRecords)
                {
                    Details.PageSize = Details.TotalRecords;
                }

                cmd = objDBAccess.CreateCommand("SocietyAuditDocumentUploadReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)" }, ex);

            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;

        }






        public int SaveAuditStartEndDate(DateTime AuditStartDate, DateTime AuditEndDate, int PKID, DateTime Feedate, SocietyAuditorAssigmentEntity _Model)
        {

            int Result = 0;
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("SaveAuditStartEndDateById", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@PKID", DBFactoryParameterType.Int, PKID);
                if (AuditStartDate != null && !AuditStartDate.ToString("dd/MM/yyyy").Contains("0001"))
                {
                    objDBAccess.AddParameterToCommand("@AuditStartDate", DBFactoryParameterType.DateTime, AuditStartDate.ToString("dd/MM/yyyy").ConvertString_ToValidDate());
                }
                if (AuditEndDate != null && !AuditEndDate.ToString("dd/MM/yyyy").Contains("0001"))
                {
                    objDBAccess.AddParameterToCommand("@AuditEndDate", DBFactoryParameterType.DateTime, AuditEndDate.ToString("dd/MM/yyyy").ConvertString_ToValidDate());
                }
                if (Feedate != null && !Feedate.ToString("dd/MM/yyyy").Contains("0001"))
                {
                    objDBAccess.AddParameterToCommand("@Feedate", DBFactoryParameterType.DateTime, Feedate.ToString("dd/MM/yyyy").ConvertString_ToValidDate());
                }

                objDBAccess.AddParameterToCommand("@IsDeterminedFormat", DBFactoryParameterType.Bit, _Model.IsDeterminedFormat);
                objDBAccess.AddParameterToCommand("@IsApprovedByGeneralAssembly", DBFactoryParameterType.Bit, _Model.IsApprovedByGeneralAssembly);
                objDBAccess.AddParameterToCommand("@IsDesiredDocumentAttached", DBFactoryParameterType.Bit, _Model.IsDesiredDocumentAttached);
                objDBAccess.AddParameterToCommand("@IsAllAuditReportDocumentsAttached", DBFactoryParameterType.Bit, _Model.IsAllAuditReportDocumentsAttached);
                objDBAccess.AddParameterToCommand("@IsComplianceReportApprovedByGeneralAssembly", DBFactoryParameterType.Bit, _Model.IsComplianceReportApprovedByGeneralAssembly);
                objDBAccess.AddParameterToCommand("@ClassificationId", DBFactoryParameterType.Int, _Model.ClassificationId);
                objDBAccess.AddParameterToCommand("@TotalActivMembers", DBFactoryParameterType.NVarchar, _Model.TotalActivMembers);
                objDBAccess.AddParameterToCommand("@ACategory", DBFactoryParameterType.NVarchar, _Model.ACategory);
                objDBAccess.AddParameterToCommand("@BCategory", DBFactoryParameterType.NVarchar, _Model.BCategory);
                objDBAccess.AddParameterToCommand("@CCategory", DBFactoryParameterType.NVarchar, _Model.CCategory);
                objDBAccess.AddParameterToCommand("@CeoName", DBFactoryParameterType.NVarchar, _Model.CeoName);
                objDBAccess.AddParameterToCommand("@IsIrregularity", DBFactoryParameterType.Bit, _Model.IsIrregularity);
                objDBAccess.AddParameterToCommand("@IrregularityType", DBFactoryParameterType.Int, _Model.IrregularityType);//b
                objDBAccess.AddParameterToCommand("@DescriptionofIrregularity", DBFactoryParameterType.NVarchar, _Model.DescriptionofIrregularity);
                objDBAccess.AddParameterToCommand("@ResponsibleOfficerName", DBFactoryParameterType.NVarchar, _Model.ResponsibleOfficerName);
                objDBAccess.AddParameterToCommand("@IrregularityAmount", DBFactoryParameterType.NVarchar, _Model.IrregularityAmount);//b
                objDBAccess.AddParameterToCommand("@ActionDescription", DBFactoryParameterType.NVarchar, _Model.ActionDescription);
                objDBAccess.AddParameterToCommand("@IrregularityOfficerName", DBFactoryParameterType.NVarchar, _Model.IrregularityOfficerName);
                objDBAccess.AddParameterToCommand("@SectionId", DBFactoryParameterType.Int, _Model.SectionId);
                objDBAccess.AddParameterToCommand("@IsProfit", DBFactoryParameterType.Bit, _Model.IsProfit);
                objDBAccess.AddParameterToCommand("@TotalMembers", DBFactoryParameterType.NVarchar, _Model.TotalMembers);
                objDBAccess.AddParameterToCommand("@AccumulateProfitLoss", DBFactoryParameterType.NVarchar, _Model.AccumulateProfitLoss);
                objDBAccess.AddParameterToCommand("@Grossprofitor", DBFactoryParameterType.NVarchar, _Model.Grossprofitor);
                objDBAccess.AddParameterToCommand("@TotalAmonut", DBFactoryParameterType.Int, _Model.TotalAmonut);
                objDBAccess.AddParameterToCommand("@Membersshareamount", DBFactoryParameterType.NVarchar, _Model.Membersshareamount);
                objDBAccess.AddParameterToCommand("@StateGovtAmount", DBFactoryParameterType.NVarchar, _Model.StateGovtAmount);
                objDBAccess.AddParameterToCommand("@IsActionisrequired", DBFactoryParameterType.Bit, _Model.IsActionisrequired);

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MenuModel", FunctionName = "SaveAuditStartEndDate(DateTime AuditStartDate, DateTime AuditEndDate,int PKID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }


        public DataTable GetChatFAQ(string SearchText, string LN = "en-us")
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetChatFAQ", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@LN", DBFactoryParameterType.NVarchar, LN);
                objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.Auditor", FunctionName = "GetChatFAQ()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }
            return dt;
        }


        public DataTable GetCountSocietyAssignedToAuditor_OLD(string FIN_YEAR_NAME, string DistrictId, string WhareClause)
        {
            DataTable resultDt = new DataTable();
            try
            {
                if (FIN_YEAR_NAME == null)
                {
                    FIN_YEAR_NAME = "";
                }

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("GetCountSocietyAssignedToAuditor", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME == "undefined" ? "" : FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, WhareClause == "undefined" || WhareClause == null ? "" : WhareClause);

                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;
        }
        [Obsolete]//Pradeep 23-05-2024
        public DataTable GetCountSocietyAssignedToAuditor(string FIN_YEAR_NAME, string DistrictId, string WhareClause)
        {
            DataTable resultDt = new DataTable();
            try
            {
                if (FIN_YEAR_NAME == null)
                {
                    FIN_YEAR_NAME = "";
                }

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("GetCountSocietyAssignedToAuditor", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME == "undefined" ? "" : FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, WhareClause == "undefined" || WhareClause == null ? "" : WhareClause);

                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;
        }

        public DataTable GetCountSocietyAssignedToAuditor_v1(string FIN_YEAR_NAME, string DistrictId, string DivisionId, int Month = 0, string IsEmpanelledCA = "")
        {
            DataTable resultDt = new DataTable();
            try
            {
                if (FIN_YEAR_NAME == null)
                {
                    FIN_YEAR_NAME = "";
                }

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("GetCountSocietyAssignedToAuditor_v1", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME == "undefined" ? "" : FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);
                objDBAccess.AddParameterToCommand("@Division_Id", DBFactoryParameterType.NVarchar, DivisionId == "undefined" || DivisionId == null ? "" : DivisionId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, Month);
                objDBAccess.AddParameterToCommand("@IsEmpanelledCA", DBFactoryParameterType.NVarchar, IsEmpanelledCA);

                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable GetCountSocietyAssignedToAuditor_v1(string FIN_YEAR_NAME, string DistrictId, string WhareClause)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;
        }

        public string SaveAuditOrder(AuditOrderEntity _Entity)
        {
            string Result = "ERROR";

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("InsertAuditOrder", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@LevelId", DBFactoryParameterType.Int, _Entity.LevelId);
                objDBAccess.AddParameterToCommand("@PlaceId", DBFactoryParameterType.Int, _Entity.PlaceId);
                objDBAccess.AddParameterToCommand("@FileName", DBFactoryParameterType.NVarchar, _Entity.FileName);
                objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, _Entity.OrderNo);
                objDBAccess.AddParameterToCommand("@SocietyCount", DBFactoryParameterType.Int, _Entity.SocietyCount);
                objDBAccess.AddParameterToCommand("@InActiveFlag", DBFactoryParameterType.Int, _Entity.InActiveFlag);
                objDBAccess.AddParameterToCommand("@SSOId", DBFactoryParameterType.NVarchar, _Entity.SSOId);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _Entity.CreatedBy);
                objDBAccess.AddParameterToCommand("@CreatedIP", DBFactoryParameterType.NVarchar, Controllers.COMMON_FUNCTION.GetIpAddress());

                Result = Convert.ToString(objDBAccess.ExecuteScalarCommand());

            }
            catch (Exception ex)
            {

                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.UserRegistrationModel", FunctionName = "SaveBankDetailmodel(SocietyRegistrationEntity _Entity)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();

            }

            return Result;
        }
        public string InActiveAuditOrder(AuditOrderEntity _Entity)
        {
            string Result = "ERROR";

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("InsertAuditOrder", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@LevelId", DBFactoryParameterType.Int, _Entity.LevelId);
                objDBAccess.AddParameterToCommand("@PlaceId", DBFactoryParameterType.Int, _Entity.PlaceId);
                objDBAccess.AddParameterToCommand("@FileName", DBFactoryParameterType.NVarchar, _Entity.FileName);

                objDBAccess.AddParameterToCommand("@SocietyCount", DBFactoryParameterType.Int, _Entity.SocietyCount);
                objDBAccess.AddParameterToCommand("@SocietyCount", DBFactoryParameterType.Int, _Entity.SocietyCount);

                objDBAccess.AddParameterToCommand("@SSOId", DBFactoryParameterType.NVarchar, _Entity.SSOId);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _Entity.CreatedBy);
                objDBAccess.AddParameterToCommand("@CreatedIP", DBFactoryParameterType.NVarchar, Controllers.COMMON_FUNCTION.GetIpAddress());

                Result = Convert.ToString(objDBAccess.ExecuteScalarCommand());

            }
            catch (Exception ex)
            {

                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.UserRegistrationModel", FunctionName = "SaveBankDetailmodel(SocietyRegistrationEntity _Entity)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();

            }

            return Result;
        }

        #region Order_Report_UMESH
        public DataTable GetOrderauditorListReport(string OrderNo, int Flag = 0)
        {
            DataTable resultDt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("GetAuditorderlistReport", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);
                //objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.NVarchar, _LoggedInUser.DistrictId);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, OrderNo);
                objDBAccess.AddParameterToCommand("@Flag", DBFactoryParameterType.Int, Flag);
                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;
        }

        public DataTable GetOrderauditorListReport_V1(ref DataPagingModel Details, string OrderNo, string fIYear, int Flag = 0)
        {
            dt.Clear();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();

                string ListType = "A";
                if (Details.SearchParameter.Where(x => x.Key == "ListType").Any())
                {
                    ListType = Details.SearchParameter.Where(x => x.Key == "ListType").Select(x => x.Value).FirstOrDefault();
                }

                string SearchText = "";
                if (Details.SearchParameter.Where(x => x.Key == "SearchText").Any())
                {
                    SearchText = Details.SearchParameter.Where(x => x.Key == "SearchText").Select(x => x.Value).FirstOrDefault();
                }

                string RequestType = "G";
                if (Details.SearchParameter.Where(x => x.Key == "RequestType").Any())
                {
                    RequestType = Details.SearchParameter.Where(x => x.Key == "RequestType").Select(x => x.Value).FirstOrDefault();
                }

                if (fIYear == null || fIYear == "0")
                {
                    fIYear = "and 1=1";

                }
                else
                {
                    fIYear = " and Fi.FIN_YEAR_MASTR_ID =" + fIYear;
                }

                objDBAccess.OpenConnection();
                if (Details.PageNumber == 1)
                {
                    cmd = objDBAccess.CreateCommand("GetAuditorderlistReport_v1", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);
                    objDBAccess.AddParameterToCommand("@Flag", DBFactoryParameterType.Int, Flag);
                    objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, OrderNo);
                    objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.NVarchar, Details.PageSize);
                    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.NVarchar, Details.PageNumber);
                    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Bit, true);
                    objDBAccess.AddParameterToCommand("@ListType", DBFactoryParameterType.NVarchar, ListType);
                    objDBAccess.AddParameterToCommand("@RequestType", DBFactoryParameterType.NVarchar, RequestType);
                    objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                    objDBAccess.AddParameterToCommand("@fIYear", DBFactoryParameterType.NVarchar, fIYear);
                    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
                }
                if (Details.IsAllRecords)
                {
                    Details.PageSize = Details.TotalRecords;
                }
                cmd = objDBAccess.CreateCommand("GetAuditorderlistReport_v1", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);
                objDBAccess.AddParameterToCommand("@Flag", DBFactoryParameterType.Int, Flag);
                objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, OrderNo);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.NVarchar, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.NVarchar, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Bit, false);
                objDBAccess.AddParameterToCommand("@ListType", DBFactoryParameterType.VARCHAR, ListType);
                objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                objDBAccess.AddParameterToCommand("@fIYear", DBFactoryParameterType.NVarchar, fIYear);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.ApplicationFlowModel", FunctionName = "GetOrderauditorListReport_V1()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }


            return dt;

        }


        public string DeleteWithresionSave(string OrderNo, string DeleteResions)
        {
            string Result = "ERROR";
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("ResionfordeleteDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, OrderNo);
                objDBAccess.AddParameterToCommand("@DeleteResions", DBFactoryParameterType.NVarchar, DeleteResions);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);

                Result = Convert.ToString(objDBAccess.ExecuteScalarCommand());

            }
            catch (Exception ex)
            {

                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.UserRegistrationModel", FunctionName = "SaveBankDetailmodel(SocietyRegistrationEntity _Entity)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();

            }

            return Result;
        }


        public string ReorderSocietiesDetails(string OrderNo, string DeleteResions, string id)
        {
            string Result = "ERROR";
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("ReorderSocietiesDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@OrderNo", DBFactoryParameterType.NVarchar, OrderNo);
                objDBAccess.AddParameterToCommand("@DeleteResions", DBFactoryParameterType.NVarchar, DeleteResions);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);
                objDBAccess.AddParameterToCommand("@Id", DBFactoryParameterType.NVarchar, id);

                Result = Convert.ToString(objDBAccess.ExecuteScalarCommand());

            }
            catch (Exception ex)
            {

                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "ReorderSocietiesDetails(string OrderNo, string DeleteResions, string id)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();

            }

            return Result;
        }


        public DataTable GetCountSocietyauditprogesslist(string FIN_YEAR_NAME, string DistrictId, string WhareClause)
        {
            DataTable resultDt = new DataTable();
            try
            {
                if (FIN_YEAR_NAME == null)
                {
                    FIN_YEAR_NAME = "";
                }

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("GetCountSocietyAuditprogrss", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, FIN_YEAR_NAME == "undefined" ? "" : FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, DistrictId == "undefined" || DistrictId == null ? "" : DistrictId);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, WhareClause == "undefined" || WhareClause == null ? "" : WhareClause);

                resultDt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SocietyAuditDocumentUploadReport(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return resultDt;
        }
        #endregion

        public string InsertAuditEmpanelled(AuditEmpanelledModel ApplicationModel)
        {
            string Result = "-1";
            int AuditEmpanelledId1 = 0;
            DBFactoryMSSQL conn = new DBFactoryMSSQL();
            SqlConnection sqlConnection = conn.GetConnection;
            SqlTransaction transaction;
            sqlConnection.Open();
            transaction = sqlConnection.BeginTransaction();

            try
            {

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

                string RBIRegistrationDate = "";
                if (!string.IsNullOrWhiteSpace(ApplicationModel.RBIRegistrationDate))
                {
                    ApplicationModel.RBIRegistrationDate = ApplicationModel.RBIRegistrationDate.Replace("-", "/");
                    RBIRegistrationDate = ApplicationModel.RBIRegistrationDate.Split('/')[2] + "/" + ApplicationModel.RBIRegistrationDate.Split('/')[1] + "/" + ApplicationModel.RBIRegistrationDate.Split('/')[0];
                }
                string NbardRegistrationDate = "";
                if (!string.IsNullOrWhiteSpace(ApplicationModel.NbardRegistrationDate))
                {
                    ApplicationModel.NbardRegistrationDate = ApplicationModel.NbardRegistrationDate.Replace("-", "/");
                    NbardRegistrationDate = ApplicationModel.NbardRegistrationDate.Split('/')[2] + "/" + ApplicationModel.NbardRegistrationDate.Split('/')[1] + "/" + ApplicationModel.NbardRegistrationDate.Split('/')[0];
                }
                string RegistrationDate = "";
                if (!string.IsNullOrWhiteSpace(ApplicationModel.RegistrationDate))
                {
                    ApplicationModel.RegistrationDate = ApplicationModel.RegistrationDate.Replace("-", "/");
                    RegistrationDate = ApplicationModel.RegistrationDate.Split('/')[2] + "/" + ApplicationModel.RegistrationDate.Split('/')[1] + "/" + ApplicationModel.RegistrationDate.Split('/')[0];
                }
                if (!string.IsNullOrWhiteSpace(RegistrationDate))
                {
                    if (Convert.ToDateTime(RegistrationDate) > DateTime.Now.AddYears(-3))
                    {
                        return "-5";
                    }
                }
                string FeeDepositDate = string.Empty;
                if (!string.IsNullOrWhiteSpace(ApplicationModel.FeeDepositDate))
                {
                    ApplicationModel.FeeDepositDate = ApplicationModel.FeeDepositDate.Replace("-", "/");
                    FeeDepositDate = ApplicationModel.FeeDepositDate.Split('/')[2] + "/" + ApplicationModel.FeeDepositDate.Split('/')[1] + "/" + ApplicationModel.FeeDepositDate.Split('/')[0];
                }

                ApplicationModel.CreatedBy = ApplicationModel.UpdatedBy = _LoggedInUser.UserId.ToString();
                ApplicationModel.CreatedIP = ApplicationModel.UpdatedIP = COMMON_FUNCTION.GetIpAddress();

                if (ApplicationModel.Status == "4" && ApplicationModel.IsSubmit && ApplicationModel.Action == null)
                {
                    ApplicationModel.Status = "5";
                }
                else if (ApplicationModel.Status == "0" && ApplicationModel.IsSubmit && ApplicationModel.Action == null)
                {
                    ApplicationModel.Status = "1";
                }
                SqlCommand cmd = new SqlCommand();

                cmd.CommandText = "Insert_AuditEmpanelled";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqlConnection;
                cmd.Transaction = transaction;
                cmd.Parameters.AddWithValue("@AuditEmpanelledId", ApplicationModel.AuditEmpanelledId);
                cmd.Parameters.AddWithValue("@ApplicantNameEn", string.IsNullOrWhiteSpace(ApplicationModel.ApplicantNameEn) ? "" : ApplicationModel.ApplicantNameEn);//ApplicationModel.ApplicantNameEn); 
                cmd.Parameters.AddWithValue("@ApplicantNameHi", string.IsNullOrWhiteSpace(ApplicationModel.ApplicantNameHi) ? "" : ApplicationModel.ApplicantNameHi);//ApplicationModel.ApplicantNameHi);
                cmd.Parameters.AddWithValue("@RegistrationNo", ApplicationModel.RegistrationNo);
                cmd.Parameters.AddWithValue("@RBIRegistrationDate", RBIRegistrationDate == "" ? null : RBIRegistrationDate);//RegDate
                cmd.Parameters.AddWithValue("@AddressEn", ApplicationModel.AddressEn);
                cmd.Parameters.AddWithValue("@AddressHi", ApplicationModel.AddressHi);
                cmd.Parameters.AddWithValue("@PinCode", ApplicationModel.PinCode);
                cmd.Parameters.AddWithValue("@ContactNo1", ApplicationModel.ContactNo1);
                cmd.Parameters.AddWithValue("@ContactNo2", ApplicationModel.ContactNo2);
                cmd.Parameters.AddWithValue("@FaxNo", ApplicationModel.FaxNo);
                cmd.Parameters.AddWithValue("@MobileNo1", ApplicationModel.MobileNo);
                cmd.Parameters.AddWithValue("@MobileNo2", ApplicationModel.MobileNo2);
                cmd.Parameters.AddWithValue("@EmailId", ApplicationModel.EmailId);
                cmd.Parameters.AddWithValue("@ApplicantType", ApplicationModel.ApplicantType);
                cmd.Parameters.AddWithValue("@RBICode", ApplicationModel.RBICode);
                cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate == "" ? null : RegistrationDate);
                cmd.Parameters.AddWithValue("@NabardCode", ApplicationModel.NabardCode);
                cmd.Parameters.AddWithValue("@NbardRegistrationDate", NbardRegistrationDate == "" ? null : NbardRegistrationDate);//NbardRegistrationDate
                cmd.Parameters.AddWithValue("@IsCompletecourse", ApplicationModel.IsCompletecourse);
                cmd.Parameters.AddWithValue("@CertificateName", ApplicationModel.CertificateName);//ApplicationModel.CertificateName
                cmd.Parameters.AddWithValue("@ExpieranceAreaRemark", ApplicationModel.ExpieranceAreaRemark);
                cmd.Parameters.AddWithValue("@Ammount", ApplicationModel.Ammount);
                cmd.Parameters.AddWithValue("@AmmountDetails", ApplicationModel.AmmountDetails);
                cmd.Parameters.AddWithValue("@CreatedBy", ApplicationModel.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                cmd.Parameters.AddWithValue("@IsSubmit", ApplicationModel.IsSubmit);
                cmd.Parameters.AddWithValue("@SSOID", _LoggedInUser.SSOID);
                cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                cmd.Parameters.AddWithValue("@Status", ApplicationModel.Status);
                cmd.Parameters.AddWithValue("@remark", ApplicationModel.remark == null ? "" : ApplicationModel.remark);

                cmd.Parameters.AddWithValue("@FeeChallan", ApplicationModel.FeeChallan);
                cmd.Parameters.AddWithValue("@FirmDiplomaCertificate", ApplicationModel.FirmDiplomaCertificate);
                cmd.Parameters.AddWithValue("@FirmMembershipCertificate", ApplicationModel.FirmMembershipCertificate);
                cmd.Parameters.AddWithValue("@FirmPracticeCertificate", ApplicationModel.FirmPracticeCertificate);
                cmd.Parameters.AddWithValue("@FirmRegistrationCertificate", ApplicationModel.FirmRegistrationCertificate);
                cmd.Parameters.AddWithValue("@FirmRegistrationNABARD", ApplicationModel.FirmRegistrationNABARD);
                cmd.Parameters.AddWithValue("@FirmTermsConditions", ApplicationModel.FirmTermsConditions);
                cmd.Parameters.AddWithValue("@FeeDepositDate", FeeDepositDate == "" ? null : FeeDepositDate);
                cmd.Parameters.AddWithValue("@IsRural", ApplicationModel.IsRural);
                cmd.Parameters.AddWithValue("@HouseNo", ApplicationModel.HouseNo);
                cmd.Parameters.AddWithValue("@LaneStreetName", ApplicationModel.LaneStreetName);
                cmd.Parameters.AddWithValue("@Locality", ApplicationModel.Locality);
                cmd.Parameters.AddWithValue("@STATE_ID", ApplicationModel.STATE_ID);
                cmd.Parameters.AddWithValue("@DISTRICT_ID", ApplicationModel.DISTRICT_ID);
                cmd.Parameters.AddWithValue("@CITY_ID", ApplicationModel.CITY_ID);
                cmd.Parameters.AddWithValue("@BLOCK_ID", ApplicationModel.BLOCK_ID);
                cmd.Parameters.AddWithValue("@WARD_ID", ApplicationModel.WARD_ID);
                cmd.Parameters.AddWithValue("@GP_ID", ApplicationModel.GP_ID);
                cmd.Parameters.AddWithValue("@VILLAGE_ID", ApplicationModel.VILLAGE_ID);
                cmd.Parameters.AddWithValue("@DIVISION_ID", ApplicationModel.DIVISION_ID);

                //cmd.Parameters.AddWithValue("@VILLAGE_ID", ApplicationModel.VILLAGE_ID);
                //cmd.Parameters.AddWithValue("@DIVISION_ID", ApplicationModel.DIVISION_ID);

                cmd.Parameters.AddWithValue("@ApplicantName", ApplicationModel.ApplicantName);
                cmd.Parameters.AddWithValue("@ApplicantAddress", ApplicationModel.ApplicantAddress);
                cmd.Parameters.AddWithValue("@ApplicantFatherName", ApplicationModel.ApplicantFatherName);
                cmd.Parameters.AddWithValue("@ApplicantAadharNo", ApplicationModel.ApplicantAadharNo);

                cmd.Parameters.AddWithValue("@IsFirm", ApplicationModel.IsFirm);
                cmd.Parameters.AddWithValue("@IsPartnerFirm", ApplicationModel.IsPartnerFirm);


                //inNum = Convert.ToInt32(cmd.ExecuteScalar());
                //;
                // var rr = cmd.ExecuteScalar();
                AuditEmpanelledId1 = Convert.ToInt32(cmd.ExecuteScalar());
                ApplicationModel.AuditEmpanelledId = AuditEmpanelledId1.ToString();
                Result = (AuditEmpanelledId1).ToString();

                //AuditEmpanelledId1 = cmd.ExecuteScalar().ToString();
                //ApplicationModel.AuditEmpanelledId = Convert.ToInt32(AuditEmpanelledId1);
                //Result = AuditEmpanelledId1;



                if (ApplicationModel.AuditformPartnership1 != null)
                {
                    string AuditformPartnershipIDS = string.Join(",", ApplicationModel.AuditformPartnership1.Select(x => x.AuditPartnershipId));
                    ApplicationModel.AuditformPartnership1.ForEach(AuditformPartnership1 =>
                    {

                        string NbardRegistrationDate1 = "";
                        if (!string.IsNullOrWhiteSpace(AuditformPartnership1.MembershipDate))
                        {
                            AuditformPartnership1.MembershipDate = AuditformPartnership1.MembershipDate.Replace("-", "/");
                            NbardRegistrationDate1 = AuditformPartnership1.MembershipDate.Split('/')[2] + "/" + AuditformPartnership1.MembershipDate.Split('/')[1] + "/" + AuditformPartnership1.MembershipDate.Split('/')[0];
                        }
                        if (!string.IsNullOrWhiteSpace(AuditformPartnership1.Name))
                        {
                            if (ApplicationModel.AuditformPartnership1 != null)
                            {
                                cmd = new SqlCommand();
                                cmd.CommandText = "Insert_AuditformPartnership";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Connection = sqlConnection;
                                cmd.Transaction = transaction;
                                cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                                cmd.Parameters.AddWithValue("@AuditPartnershipId", AuditformPartnership1.AuditPartnershipId);
                                cmd.Parameters.AddWithValue("@Name", AuditformPartnership1.Name);
                                cmd.Parameters.AddWithValue("@PartnerName", AuditformPartnership1.PartnerName);
                                cmd.Parameters.AddWithValue("@MembershipNumber", AuditformPartnership1.MembershipNumber);
                                cmd.Parameters.AddWithValue("@MembershipDate", NbardRegistrationDate1);
                                cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                                cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                                cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                                cmd.Parameters.AddWithValue("@AuditCertificateFileName", AuditformPartnership1.AuditCertificateFileName);
                                cmd.Parameters.AddWithValue("@MembershipCertificateFileName", AuditformPartnership1.MembershipCertificateFileName);
                                cmd.Parameters.AddWithValue("@PracticeCertificateFileName", AuditformPartnership1.PracticeCertificateFileName);
                                cmd.Parameters.AddWithValue("@Ids", AuditformPartnershipIDS);
                                cmd.ExecuteScalar();
                            }
                        }
                    });
                }
                else if (ApplicationModel.Action == null)
                {
                    cmd = new SqlCommand();
                    cmd.CommandText = "Insert_AuditformPartnership";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = sqlConnection;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                    cmd.Parameters.AddWithValue("@AuditPartnershipId", 1);
                    cmd.Parameters.AddWithValue("@Name", "");
                    cmd.Parameters.AddWithValue("@PartnerName", "");
                    cmd.Parameters.AddWithValue("@MembershipNumber", "");
                    cmd.Parameters.AddWithValue("@MembershipDate", "");
                    cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                    cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                    cmd.Parameters.AddWithValue("@Action", 0);
                    cmd.Parameters.AddWithValue("@AuditCertificateFileName", "");
                    cmd.Parameters.AddWithValue("@MembershipCertificateFileName", "");
                    cmd.Parameters.AddWithValue("@PracticeCertificateFileName", "");
                    cmd.Parameters.AddWithValue("@Ids", "");
                    cmd.ExecuteScalar();
                }



                if (ApplicationModel.AuditfirmAddressdetails1 != null)
                {
                    string AuditformPartnershipIDS = string.Join(",", ApplicationModel.AuditfirmAddressdetails1.Select(x => x.AuditfirmAddressId));
                    ApplicationModel.AuditfirmAddressdetails1.ForEach(AuditfirmAddressdetails1 =>
                    {
                        if (!string.IsNullOrWhiteSpace(AuditfirmAddressdetails1.Name))
                        {

                            if (ApplicationModel.AuditfirmAddressdetails1 != null)
                            {
                                cmd = new SqlCommand();
                                cmd.CommandText = "Insert_AuditfirmAddressdetails";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Connection = sqlConnection;
                                cmd.Transaction = transaction;
                                cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                                cmd.Parameters.AddWithValue("@AuditfirmAddressId", AuditfirmAddressdetails1.AuditfirmAddressId);
                                cmd.Parameters.AddWithValue("@Name", AuditfirmAddressdetails1.Name);
                                cmd.Parameters.AddWithValue("@MobileNo", AuditfirmAddressdetails1.MobileNo);
                                cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                                cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                                cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                                cmd.Parameters.AddWithValue("@Ids", AuditformPartnershipIDS);
                                cmd.ExecuteScalar();
                            }
                        }
                    });
                }
                else if (ApplicationModel.Action == null)
                {
                    cmd = new SqlCommand();
                    cmd.CommandText = "Insert_AuditfirmAddressdetails";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = sqlConnection;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                    cmd.Parameters.AddWithValue("@AuditfirmAddressId", 1);
                    cmd.Parameters.AddWithValue("@Name", "");
                    cmd.Parameters.AddWithValue("@MobileNo", "");
                    cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                    cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                    cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                    cmd.Parameters.AddWithValue("@Ids", "");
                    cmd.ExecuteScalar();

                }


                if (ApplicationModel.FirmParemenentTraniningDetails1 != null)
                {
                    string AuditformPartnershipIDS = string.Join(",", ApplicationModel.FirmParemenentTraniningDetails1.Select(x => x.FirmParemenentTraniningId));
                    ApplicationModel.FirmParemenentTraniningDetails1.ForEach(FirmParemenentTraniningDetails1 =>
                    {
                        if (!string.IsNullOrWhiteSpace(FirmParemenentTraniningDetails1.AssistantName))
                        {
                            if (ApplicationModel.FirmParemenentTraniningDetails1 != null)
                            {
                                cmd = new SqlCommand();
                                cmd.CommandText = "Insert_FirmParemenentTraniningDetails";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Connection = sqlConnection;
                                cmd.Transaction = transaction;
                                cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                                cmd.Parameters.AddWithValue("@FirmParemenentTraniningId", FirmParemenentTraniningDetails1.FirmParemenentTraniningId);
                                cmd.Parameters.AddWithValue("@AssistantName", FirmParemenentTraniningDetails1.AssistantName);
                                cmd.Parameters.AddWithValue("@Education", FirmParemenentTraniningDetails1.Education);
                                cmd.Parameters.AddWithValue("@Experiance", FirmParemenentTraniningDetails1.Experiance);
                                cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                                cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                                cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                                cmd.Parameters.AddWithValue("@Ids", AuditformPartnershipIDS);
                                cmd.ExecuteScalar();
                            }
                        }
                    });
                }
                else if (ApplicationModel.Action == null)
                {
                    cmd = new SqlCommand();
                    cmd.CommandText = "Insert_FirmParemenentTraniningDetails";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = sqlConnection;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@AuditEmpanelledId", AuditEmpanelledId1);
                    cmd.Parameters.AddWithValue("@FirmParemenentTraniningId", 1);
                    cmd.Parameters.AddWithValue("@AssistantName", "");
                    cmd.Parameters.AddWithValue("@Education", "");
                    cmd.Parameters.AddWithValue("@Experiance", "");
                    cmd.Parameters.AddWithValue("@CreatedBy", _LoggedInUser.UserRoleDeptMappingId);
                    cmd.Parameters.AddWithValue("@CreatedIP", ApplicationModel.CreatedIP);
                    cmd.Parameters.AddWithValue("@Action", ApplicationModel.Action);
                    cmd.Parameters.AddWithValue("@Ids", "");
                    cmd.ExecuteScalar();
                }
                if (Result != "-1" && Result != "0")
                {
                    //Result = "1";
                    transaction.Commit();
                }
                else
                {
                    Result = "-1";
                    transaction.Rollback();
                }
            }
            catch (Exception ex)
            {
                Result = "-1";
                transaction.Rollback();
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.ComplainUnderSectionModel", FunctionName = "  InsertUpdateComplainUnderSection(ComplainUnderSectionModel Applicationdatat)" }, ex);

            }
            finally
            {
                sqlConnection.Close();
            }

            return Result;

        }

        public string SetAuditEmpanelledFinalSubmit(string TransectionId)
        {
            DataTable resultDt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("SetAuditEmpanelledFinalSubmit", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@TransectionId", DBFactoryParameterType.NVarchar, TransectionId);

                objDBAccess.ExecuteCommand();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable SetAuditEmpanelledFinalSubmit(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return "1";
        }

        public string UpdateAuditEmpanelledCertificate(string Id, string Name)
        {
            DataTable resultDt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("UpdateAuditEmpanelledCertificate", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Id", DBFactoryParameterType.NVarchar, Id);
                objDBAccess.AddParameterToCommand("@Name", DBFactoryParameterType.NVarchar, Name);
                objDBAccess.ExecuteCommand();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable UpdateAuditEmpanelledCertificate(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return "1";
        }
        public string DeleteAuditEmpanelledDetails(int Id, string Type)
        {
            DataTable resultDt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("DeleteAuditEmpanelledDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Id", DBFactoryParameterType.NVarchar, Id);
                objDBAccess.AddParameterToCommand("@Type", DBFactoryParameterType.NVarchar, Type);
                objDBAccess.ExecuteCommand();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.MISModel", FunctionName = "public DataTable DeleteAuditEmpanelledDetails(ref DataPagingModel Details)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return "1";
        }
        public DataTable GetAuditEmpanelledDetails()
        {
            DataTable dt1 = new DataTable();
            try
            {
                // string WhereClause = "";
                int IsAdmin = 0;
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                if (_LoggedInUser.SSOID == "UMESHCJ.DOIT")
                    IsAdmin = 1;
                else
                    IsAdmin = 2;



                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("Get_AuditEmpanelledDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SSOID", DBFactoryParameterType.NVarchar, _LoggedInUser.SSOID);
                objDBAccess.AddParameterToCommand("@IsAdmin", DBFactoryParameterType.Int, IsAdmin);
                //objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                //objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, 0);

                //cmd.Parameters.AddWithValue("@SSOID", _LoggedInUser.SSOID);

                dt1 = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.SocietyModel", FunctionName = "DataTable GetworkscopedataList(int SocietyId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt1;
        }


        public DataTable GetAuditEmpanelledList(ref DataPagingModel Details)
        {
            dt.Clear();
            try
            {
                objDBAccess.OpenConnection();

                string whereCase = "";
                string ApplicationStatus = "";
                string StatusId = "0";
                string SearchText = "";
                string ApplicantType = "0";
                string FinancialYear = "0";
                if (Details.SearchParameter.Where(x => x.Key == "StatusId").Any())
                {
                    StatusId = Details.SearchParameter.Where(x => x.Key == "StatusId").Select(x => x.Value).FirstOrDefault().Replace(" ", "");
                }

                if (Details.SearchParameter.Where(x => x.Key == "SearchText").Any())
                {
                    SearchText = Details.SearchParameter.Where(x => x.Key == "SearchText").Select(x => x.Value).FirstOrDefault().Replace(" ", "");
                }

                if (Details.SearchParameter.Where(x => x.Key == "ApplicantType").Any())
                {
                    ApplicantType = Details.SearchParameter.Where(x => x.Key == "ApplicantType").Select(x => x.Value).FirstOrDefault().Replace(" ", "");
                }
                if (Details.SearchParameter.Where(x => x.Key == "FinancialYear").Any())
                {
                    FinancialYear = Details.SearchParameter.Where(x => x.Key == "FinancialYear").Select(x => x.Value).FirstOrDefault().Replace(" ", "");
                }


                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                if (Details.PageNumber == 1)
                {
                    cmd = objDBAccess.CreateCommand("Get_AuditEmpanelledList", DBFactoryCommandType.PROCEDURE_COMMAND);
                    objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                    objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                    objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                    objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, true);
                    objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                    objDBAccess.AddParameterToCommand("@StatusId", DBFactoryParameterType.NVarchar, StatusId);
                    objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                    objDBAccess.AddParameterToCommand("@ApplicantType", DBFactoryParameterType.NVarchar, ApplicantType);
                    objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.NVarchar, FinancialYear);
                    Details.TotalRecords = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
                }
                if (Details.IsAllRecords)
                {
                    Details.PageSize = Details.TotalRecords;
                }
                cmd = objDBAccess.CreateCommand("Get_AuditEmpanelledList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.NVarchar, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@PageSize", DBFactoryParameterType.Int, Details.PageSize);
                objDBAccess.AddParameterToCommand("@PageNumber", DBFactoryParameterType.Int, Details.PageNumber);
                objDBAccess.AddParameterToCommand("@IsRowCount", DBFactoryParameterType.Int, false);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, whereCase);
                objDBAccess.AddParameterToCommand("@StatusId", DBFactoryParameterType.NVarchar, StatusId);
                objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                objDBAccess.AddParameterToCommand("@ApplicantType", DBFactoryParameterType.NVarchar, ApplicantType);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.NVarchar, FinancialYear);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.ApplicationFlowModel", FunctionName = "GetAuditEmpanelledList()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
                dt.Dispose();
            }



            return dt;
        }



        public DataSet GetAuditEmpanelledDetailsByID(int AuditEmpanelledID)
        {
            DataSet dt1 = new DataSet();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                SqlCommand cmd = new SqlCommand();
                objDBAccess.OpenConnection();
                cmd = objDBAccess.CreateCommand("Get_AllAuditEmpanelledDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@AuditEmpanelledID", DBFactoryParameterType.Int, AuditEmpanelledID);
                //dt1 = objDBAccess.GetTable();
                dt1 = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.SocietyModel", FunctionName = "DataTable GetworkscopedataList(int SocietyId)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt1;
        }

        #region Madhhuri chk If Society Previously Audit By CA or Department

        public string chkIfSocietyPreviouslyAuditByCAorDepartment(string SocietyIdEnc)
        {
            string result = "";
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("sp_chkIfSocietyPreviouslyAuditByCAorDepartment", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyIdEnc", DBFactoryParameterType.NVarchar, SocietyIdEnc);
                result = objDBAccess.ExecuteScalarCommand().ToString();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.EntryFormModel", FunctionName = "chkIfSocietyPreviouslyAuditByCAorDepartment(string SocietyIdEnc)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return result;
        }
        #endregion

        public DataSet GetFinYearFilterData(string actionName = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = new SqlCommand();
                cmd = objDBAccess.CreateCommand("p_GetAuditorFinYear", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, actionName);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetFinYearFilterData(string actionName = '" + actionName + "')" }, ex);
            }

            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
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
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.KPIModel", FunctionName = "GetUserDetailsBySSO(string SSOID)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public int AuditMprCommitteeCurrentYearInsert(
            AuditMprCommitteeCurrentYear obj)
        {
            int Result = -1;

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Insert_AuditMprCommitteeCurrentYear",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.NVarchar,
                    obj.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@Month",
                    DBFactoryParameterType.Int,
                    obj.Month);

                objDBAccess.AddParameterToCommand(
                    "@DistrictId",
                    DBFactoryParameterType.Int,
                    obj.DistrictId);

                objDBAccess.AddParameterToCommand(
                    "@CommitteeTypeId",
                    DBFactoryParameterType.Int,
                    obj.CommitteeTypeId);

                objDBAccess.AddParameterToCommand(
                    "@TotalCommitteesCurrentYear",
                    DBFactoryParameterType.Int,
                    (object)obj.TotalCommitteesCurrentYear ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@ProposalDepartment",
                    DBFactoryParameterType.Int,
                    (object)obj.ProposalDepartment ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@ProposalCA",
                    DBFactoryParameterType.Int,
                    (object)obj.ProposalCA ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AllocationDepartment",
                    DBFactoryParameterType.Int,
                    (object)obj.AllocationDepartment ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AllocationCA",
                    DBFactoryParameterType.Int,
                    (object)obj.AllocationCA ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AuditedProposalDepartment",
                    DBFactoryParameterType.Int,
                    (object)obj.AuditedProposalDepartment ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AuditedProposalCA",
                    DBFactoryParameterType.Int,
                    (object)obj.AuditedProposalCA ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AuditedAllocationDepartment",
                    DBFactoryParameterType.Int,
                    (object)obj.AuditedAllocationDepartment ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@AuditedAllocationCA",
                    DBFactoryParameterType.Int,
                    (object)obj.AuditedAllocationCA ?? DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@CreatedBy",
                    DBFactoryParameterType.Int,
                    obj.CreatedBy);

                Result = Convert.ToInt32(
                    objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                Result = -1;

                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.SocietyModel",
                        FunctionName = "AuditMprCommitteeCurrentYearInsert"
                    },
                    ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return Result;
        }



        public int SaveCurrentYearMPR(AuditMprCurrentYearRequest request)
        {
            int Result = 0;

            UserEntity _LoggedInUser =
                (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null ||
                request == null ||
                request.Records == null ||
                request.Records.Count == 0)
            {
                return 0;
            }

            try
            {
                DataTable table = new DataTable();

                table.Columns.Add("CommitteeTypeId", typeof(int));
                table.Columns.Add("TotalCommitteesCurrentYear", typeof(int));
                table.Columns.Add("ProposalDepartment", typeof(int));
                table.Columns.Add("ProposalCA", typeof(int));
                table.Columns.Add("AllocationDepartment", typeof(int));
                table.Columns.Add("AllocationCA", typeof(int));
                table.Columns.Add("ProposalAllocationRemaining", typeof(int));

                table.Columns.Add("CurrentAuditedProposalDepartment", typeof(int));
                table.Columns.Add("CurrentAuditedProposalCA", typeof(int));
                table.Columns.Add("CurrentAuditedAllocationDepartment", typeof(int));
                table.Columns.Add("CurrentAuditedAllocationCA", typeof(int));

                table.Columns.Add("PreviousAuditedProposalDepartment", typeof(int));
                table.Columns.Add("PreviousAuditedProposalCA", typeof(int));
                table.Columns.Add("PreviousAuditedAllocationDepartment", typeof(int));
                table.Columns.Add("PreviousAuditedAllocationCA", typeof(int));

                foreach (var item in request.Records)
                {
                    table.Rows.Add(
                        item.CommitteeTypeId,
                        item.TotalCommitteesCurrentYear,
                        item.ProposalDepartment,
                        item.ProposalCA,
                        item.AllocationDepartment,
                        item.AllocationCA,
                        item.ProposalAllocationRemaining,
                        item.CurrentAuditedProposalDepartment,
                        item.CurrentAuditedProposalCA,
                        item.CurrentAuditedAllocationDepartment,
                        item.CurrentAuditedAllocationCA,
                        item.PreviousAuditedProposalDepartment,
                        item.PreviousAuditedProposalCA,
                        item.PreviousAuditedAllocationDepartment,
                        item.PreviousAuditedAllocationCA
                    );
                }

                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditMprCommitteeCurrentYear",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@DistrictId",
                    DBFactoryParameterType.Int,
                    request.DistrictId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    request.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@Month",
                    DBFactoryParameterType.Int,
                    request.Month);

                objDBAccess.AddParameterToCommand(
                    "@Office",
                    DBFactoryParameterType.Int,
                    request.Office);

                objDBAccess.AddParameterToCommand(
                    "@RoleId",
                    DBFactoryParameterType.Int,
                    request.RoleId);

                objDBAccess.AddParameterToCommand(
                    "@CreatedBy",
                    DBFactoryParameterType.Int,
                    request.UpdatedBy);

                objDBAccess.AddParameterToCommand(
                    "@UserRoleMappingId",
                    DBFactoryParameterType.Int,
                    request.UserRoleMappingId);

                SqlParameter parameter = cmd.Parameters.Add(
                    "@Records", SqlDbType.Structured);

                parameter.TypeName = "dbo.AuditMprCurrentYearTableType";
                parameter.Value = table;

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveCurrentYearMPR"
                    }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return Result;
        }



        public DataTable GetCurrentYearMPR(
            int districtId,
            string financialYear,
            byte month,
            long userId,
            int roleId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Get_AuditMprCommitteeCurrentYear",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@DistrictId",
                    DBFactoryParameterType.Int,
                    districtId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    financialYear);

                objDBAccess.AddParameterToCommand(
                    "@Month",
                    DBFactoryParameterType.Int,
                    month);

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.Int,
                    userId);

                objDBAccess.AddParameterToCommand(
                    "@RoleId",
                    DBFactoryParameterType.Int,
                    roleId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetCurrentYearMPR"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetAuditFeesDetails(int month, string financialYear, int districtId)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_Get_AuditMPRFees_v1", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, districtId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.VARCHAR, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetAuditFeesDetails()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }

        public int SaveAuditResult(List<AuditMprFeesModel> model)
        {
            int Result = 0;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null || model == null || model.Count == 0)
            {
                return 0;
            }
            try
            {
                var firstRecord = model.FirstOrDefault();
                string financialYear = firstRecord?.FinancialYear;
                int month = firstRecord?.Month ?? 0;
                // TODO: 
                DataTable table = new DataTable();
                table.Columns.Add("CommitteeTypeId", typeof(int));
                table.Columns.Add("PreviousOutstanding", typeof(decimal));
                table.Columns.Add("PreviousMonthCurrentYearAssessment", typeof(decimal));
                table.Columns.Add("PreviousMonthBacklogRecovery", typeof(decimal));
                table.Columns.Add("PreviousMonthCurrentYearRecovery", typeof(decimal));
                table.Columns.Add("CurrentMonthCurrentYearAssessment", typeof(decimal));
                table.Columns.Add("CurrentMonthBacklogRecovery", typeof(decimal));
                table.Columns.Add("CurrentMonthCurrentYearRecovery", typeof(decimal));

                foreach (var item in model)
                {
                    table.Rows.Add(
                        item.CommitteeTypeId,
                        item.PreviousOutstanding,
                        item.PreviousMonthCurrentYearAssessment,
                        item.PreviousMonthBacklogRecovery,
                        item.PreviousMonthCurrentYearRecovery,
                        item.CurrentMonthCurrentYearAssessment,
                        item.CurrentMonthBacklogRecovery,
                        item.CurrentMonthCurrentYearRecovery
                    );
                }
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_Save_AuditMprFees", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, _LoggedInUser.DistrictId);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, month);

                SqlParameter parameter = cmd.Parameters.Add("@Records", SqlDbType.Structured);
                parameter.TypeName = "dbo.AuditMprFeesTableType";
                parameter.Value = table;

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditMprFeesModel", FunctionName = "SaveAuditResult" }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }

        public DataTable GetAllAuditorSalePurchaseList(int? KVSSId, string financialYear)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_Get_AuditPurchaseSaleDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.VARCHAR, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetAllAuditorSalePurchaseList()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }

        public int SaveAuditorSalePurchase(AuditSPRequest request)
        {
            int Result = 0;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null || request == null || request.KVSSId == 0)
            {
                return 0;
            }
            try
            {
                string financialYear = request.FinancialYear;
                int KVSSId = request.KVSSId;
                // TODO: 
                DataTable table = new DataTable();
                table.Columns.Add("ItemId", typeof(int));
                table.Columns.Add("ParentItemId", typeof(int));
                table.Columns.Add("ItemName_Hi", typeof(string));
                table.Columns.Add("ItemName_En", typeof(string));
                table.Columns.Add("OpeningQty", typeof(decimal));
                table.Columns.Add("OpeningRate", typeof(decimal));
                table.Columns.Add("OpeningAmount", typeof(decimal));
                table.Columns.Add("ReceiptQty", typeof(decimal));
                table.Columns.Add("ReceiptRate", typeof(decimal));
                table.Columns.Add("ReceiptAmount", typeof(decimal));
                table.Columns.Add("SalesQty", typeof(decimal));
                table.Columns.Add("SalesRate", typeof(decimal));
                table.Columns.Add("SalesAmount", typeof(decimal));
                table.Columns.Add("ClosingQty", typeof(decimal));
                table.Columns.Add("ClosingRate", typeof(decimal));
                table.Columns.Add("ClosingAmount", typeof(decimal));
                table.Columns.Add("ItemUnit", typeof(string));

                foreach (var item in request.StockDetails)
                {
                    table.Rows.Add(
                        item.ItemId,
                        item.ParentItemId,
                        item.ItemName_Hi,
                        item.ItemName_En,
                        item.OpeningQty,
                        item.OpeningRate,
                        item.OpeningAmount,
                        item.ReceiptQty,
                        item.ReceiptRate,
                        item.ReceiptAmount,
                        item.SalesQty,
                        item.SalesRate,
                        item.SalesAmount,
                        item.ClosingQty,
                        item.ClosingRate,
                        item.ClosingAmount,
                        item.ItemUnit
                    );
                }

                //var tbl = table;
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_Save_AuditSPDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Int, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);

                SqlParameter parameter = cmd.Parameters.Add("@Records", SqlDbType.Structured);
                parameter.TypeName = "dbo.AuditSPTableType";
                parameter.Value = table;

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditorPurchaseSale", FunctionName = "SaveAuditorSalePurchase" }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }


        public int SaveAuditorAppropriation(AuditorAppropriationRequest request)
        {
            int Result = 0;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null || request == null || request.KVSSId == 0)
            {
                return 0;
            }
            try
            {
                string financialYear = request.FinancialYear;
                int KVSSId = request.KVSSId;
                // TODO: 
                DataTable table = new DataTable();
                table.Columns.Add("ParticularId", typeof(int));
                table.Columns.Add("CurrentYearAmount", typeof(decimal));

                foreach (var item in request.AppropriationList)
                {
                    table.Rows.Add(
                        item.ParticularId,
                        item.CurrentYearAmount
                    );
                }

                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_Save_AuditorAppropriationDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.Int, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);

                SqlParameter parameter = cmd.Parameters.Add("@AppropriationList", SqlDbType.Structured);
                parameter.TypeName = "dbo.AuditorAppropriationTableType";
                parameter.Value = table;

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditorAppropriation", FunctionName = "SaveAuditorAppropriation" }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }

        /*  Auditor flow */
        public DataSet GetAuditAccountHeaderMasterData(int? tabId, int? kvssId, string financialYear)
        {
            DataSet ds = new DataSet();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_GetAuditAccountHeaderMaster",
                    DBFactoryCommandType.PROCEDURE_COMMAND);



                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    tabId.HasValue ? (object)tabId.Value : DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    kvssId.HasValue ? (object)kvssId.Value : DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    string.IsNullOrEmpty(financialYear)
                        ? (object)DBNull.Value
                        : financialYear);

                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetAuditAccountHeaderMasterData()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }





        public DataTable SaveAuditAccountOpeningBalance(
            int kvssId,
            int tabId,
            string financialYear,
            long userId,
            DataTable details,
            DataTable dtCustomHeaderDetails)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditAccountOpeningBalance",
                    DBFactoryCommandType.PROCEDURE_COMMAND
                );

                objDBAccess.AddParameterToCommand(
                    "@KVSSId", DBFactoryParameterType.Int, kvssId);

                objDBAccess.AddParameterToCommand(
                    "@TabId", DBFactoryParameterType.Int, tabId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);

                objDBAccess.AddParameterToCommand(
                    "@UserId", DBFactoryParameterType.BigInt, userId);

                // 1. Normal Opening Balance TVP
                SqlParameter tvpParameter = cmd.Parameters.Add(
                    "@OpeningBalanceDetails",
                    SqlDbType.Structured
                );

                tvpParameter.TypeName = "dbo.AuditAccountOpeningBalanceType";
                tvpParameter.Value = details;

                // 2. Custom Header TVP
                SqlParameter customHeaderParameter = cmd.Parameters.Add(
                    "@CustomHeaderDetails",
                    SqlDbType.Structured
                );

                customHeaderParameter.TypeName = "dbo.AuditAccountCustomHeaderType";
                customHeaderParameter.Value = dtCustomHeaderDetails;

                // Execute Stored Procedure
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditAccountOpeningBalance"
                    },
                    ex
                );
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }



        //    public DataTable SaveAuditAccountOpeningBalance(int kvssId,
        //int tabId,
        //string financialYear,
        //long userId,
        //DataTable details, DataTable dtCustomHeaderDetails)
        //    {
        //        DataTable dt = new DataTable();



        //        try
        //        {
        //            objDBAccess.OpenConnection();

        //            SqlCommand cmd = objDBAccess.CreateCommand(
        //                "USP_Save_AuditAccountOpeningBalance",
        //                DBFactoryCommandType.PROCEDURE_COMMAND
        //            );

        //            objDBAccess.AddParameterToCommand(
        //                "@KVSSId", DBFactoryParameterType.Int, kvssId);

        //            objDBAccess.AddParameterToCommand(
        //                "@TabId", DBFactoryParameterType.Int, tabId);

        //            objDBAccess.AddParameterToCommand(
        //                "@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);

        //            objDBAccess.AddParameterToCommand(
        //                "@UserId", DBFactoryParameterType.BigInt, userId);

        //            // Table-Valued Parameter
        //            SqlParameter tvpParameter = cmd.Parameters.Add(
        //                "@OpeningBalanceDetails",
        //                SqlDbType.Structured
        //            );

        //            tvpParameter.TypeName = "dbo.AuditAccountOpeningBalanceType";
        //            tvpParameter.Value = details;

        //            dt = objDBAccess.GetTable();
        //        }
        //        catch (Exception ex)
        //        {
        //            objILogger.ErrorHandle(
        //                new ErrorLogEntity()
        //                {
        //                    PageName = "Cooperative.Models.AuditorModel",
        //                    FunctionName = "SaveAuditAccountOpeningBalance"
        //                },
        //                ex
        //            );
        //        }
        //        finally
        //        {
        //            objDBAccess.CloseConnection();
        //        }

        //        return dt;
        //    }



        public DataTable SaveAuditAccountCustomHeader(
    AuditAccountCustomHeaderRequest request, long userId)
        {

            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditAccountCustomHeader",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@HeaderId", DBFactoryParameterType.Int, request.HeaderId);

                objDBAccess.AddParameterToCommand(
                    "@ParentHeaderId", DBFactoryParameterType.Int, request.ParentHeaderId);

                objDBAccess.AddParameterToCommand(
                    "@TabId", DBFactoryParameterType.Int, request.TabId);

                objDBAccess.AddParameterToCommand(
                    "@SocietyTypeId", DBFactoryParameterType.Int, request.SocietyTypeId);

                // Use NVARCHAR parameters because the heading fields are Unicode.
                cmd.Parameters.Add("@HeaderNameEnglish", SqlDbType.NVarChar, 250).Value =
                    request.HeaderNameEnglish ?? "";

                cmd.Parameters.Add("@HeaderNameHindi", SqlDbType.NVarChar, 250).Value =
                    request.HeaderNameHindi ?? "";

                objDBAccess.AddParameterToCommand(
                    "@KVSSId", DBFactoryParameterType.Int, request.KVSSId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear", DBFactoryParameterType.VARCHAR, request.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@OpeningBalance", DBFactoryParameterType.Double, request.OpeningBalance);

                objDBAccess.AddParameterToCommand(
                    "@UserId", DBFactoryParameterType.BigInt, userId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditAccountCustomHeader()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataTable DeleteAuditAccountCustomHeader(int headerId, int kvssSocietyId, long userId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Delete_AuditAccountCustomHeader",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@HeaderId",
                    DBFactoryParameterType.Int,
                    headerId);

                objDBAccess.AddParameterToCommand(
                    "@KVSSSocietyId",
                    DBFactoryParameterType.Int,
                    kvssSocietyId);

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.BigInt,
                    userId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "DeleteAuditAccountCustomHeader()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public DataTable GetAppropriationDetails(int KVSSId, string financialYear)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_Get_AuditorAppropriationDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.VARCHAR, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetAppropriationDetails(int KVSSId, string financialYear)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }



        public DataSet GetAuditAssetClassificationDetailsData(
    int kvssId,
    string financialYear,
    int? tabId)
        {
            DataSet ds = new DataSet();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Get_AuditAssetClassificationDetails",
                    DBFactoryCommandType.PROCEDURE_COMMAND
                );

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    kvssId
                );

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    financialYear
                );

                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    tabId.HasValue
                        ? (object)tabId.Value
                        : DBNull.Value
                );

                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetAuditAssetClassificationDetailsData()"
                    },
                    ex
                );
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }





        public DataSet GetAuditAccountHeaderMasterAssestClassificationData(
     int? tabId,
     int? kvssId,
     string financialYear)
        {
            DataSet ds = new DataSet();
            tabId = 1;
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_GetAuditAccountHeaderMasterAssestClassification",
                    DBFactoryCommandType.PROCEDURE_COMMAND
                );

                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    tabId.HasValue ? (object)tabId.Value : DBNull.Value
                );

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    kvssId.HasValue ? (object)kvssId.Value : DBNull.Value
                );

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    string.IsNullOrEmpty(financialYear)
                        ? (object)DBNull.Value
                        : financialYear
                );

                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName =
                            "GetAuditAccountHeaderMasterAssestClassificationData()"
                    },
                    ex
                );
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }



        public DataTable SaveAuditAssetClassificationDetails(
            AuditAssetClassificationSaveRequest request,
            long userId)
        {
            DataTable dt = new DataTable();

            try
            {
                // Prepare TVP DataTable
                DataTable detailsTable = new DataTable();

                detailsTable.Columns.Add("HeaderId", typeof(int));
                detailsTable.Columns.Add("NatureOfFacility", typeof(string));
                detailsTable.Columns.Add("DateOfAdvance", typeof(DateTime));
                detailsTable.Columns.Add("Principal", typeof(decimal));
                detailsTable.Columns.Add("Interest", typeof(decimal));
                detailsTable.Columns.Add("TotalOverdue", typeof(decimal));
                detailsTable.Columns.Add("PeriodOfOutstanding", typeof(int));
                detailsTable.Columns.Add("StandardAmount", typeof(decimal));
                detailsTable.Columns.Add("SubStandardAmount", typeof(decimal));
                detailsTable.Columns.Add("DoubtfulIAmount", typeof(decimal));
                detailsTable.Columns.Add("DoubtfulIIAmount", typeof(decimal));
                detailsTable.Columns.Add("DoubtfulIIIAmount", typeof(decimal));
                detailsTable.Columns.Add("LossAssetAmount", typeof(decimal));

                foreach (var item in request.Details)
                {
                    detailsTable.Rows.Add(
                        item.HeaderId,
                        item.NatureOfFacility ?? "",
                        item.DateOfAdvance.HasValue
                            ? (object)item.DateOfAdvance.Value
                            : DBNull.Value,
                        item.Principal,
                        item.Interest,
                        item.TotalOverdue,
                        item.PeriodOfOutstanding,
                        item.StandardAmount,
                        item.SubStandardAmount,
                        item.DoubtfulIAmount,
                        item.DoubtfulIIAmount,
                        item.DoubtfulIIIAmount,
                        item.LossAssetAmount
                    );
                }

                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditAssetClassificationDetails",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    request.KVSSId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    request.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    request.TabId.HasValue
                        ? (object)request.TabId.Value
                        : DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@IsDraft",
                    DBFactoryParameterType.Int,
                    request.IsDraft ? 1 : 0);

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.BigInt,
                    userId);

                // Add Table-Valued Parameter
                SqlParameter tvpParameter =
                    cmd.Parameters.Add("@Details", SqlDbType.Structured);

                tvpParameter.TypeName =
                    "dbo.AuditAssetClassificationDetailType";

                tvpParameter.Value = detailsTable;

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditAssetClassificationDetails()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        public DataSet GetAuditAssetClassificationSummary(
    int kvssId,
    string financialYear,
    int? tabId)
        {
            DataSet ds = new DataSet();

            DBFactoryMSSQL objDBAccess = new DBFactoryMSSQL();

            try
            {
                objDBAccess.OpenConnection();

                objDBAccess.CreateCommand(
                    "USP_Get_AuditAssetClassificationSummary",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    kvssId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    financialYear);

                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    tabId.HasValue ? (object)tabId.Value : DBNull.Value);

                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditAssetClassificationSummary"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }



        public DataTable SaveAuditAssetClassificationSummary(
            AuditAssetClassificationSummarySaveRequest request,
            long userId)
        {
            DataTable dt = new DataTable();

            try
            {
                // Prepare TVP DataTable
                DataTable detailsTable = new DataTable();

                detailsTable.Columns.Add("SortOrder", typeof(int));
                detailsTable.Columns.Add("Category", typeof(string));
                detailsTable.Columns.Add("AccountCount", typeof(int));
                detailsTable.Columns.Add("Outstanding", typeof(decimal));
                detailsTable.Columns.Add("Rate", typeof(decimal));
                detailsTable.Columns.Add("ProvisionRequired", typeof(decimal));
                detailsTable.Columns.Add("OldProvision", typeof(decimal));
                detailsTable.Columns.Add("RequiredProvision", typeof(decimal));

                foreach (var item in request.Details)
                {
                    detailsTable.Rows.Add(
                        item.SortOrder,
                        item.Category ?? "",
                        item.AccountCount,
                        item.Outstanding,
                        item.Rate,
                        item.ProvisionRequired,
                        item.OldProvision,
                        item.RequiredProvision
                    );
                }

                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditAssetClassificationSummary",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    request.KVSSId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    request.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@TabId",
                    DBFactoryParameterType.Int,
                    request.TabId.HasValue
                        ? (object)request.TabId.Value
                        : DBNull.Value);

                objDBAccess.AddParameterToCommand(
                    "@IsDraft",
                    DBFactoryParameterType.Int,
                    request.IsDraft ? 1 : 0);



                objDBAccess.AddParameterToCommand(
                    "@ODRate",
                    DBFactoryParameterType.Float,
                    request.ODRate);

                objDBAccess.AddParameterToCommand(
                    "@ODProvisionRequired",
                    DBFactoryParameterType.Float,
                    request.ODProvisionRequired);

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.BigInt,
                    userId);

                // Add Table-Valued Parameter
                SqlParameter tvpParameter =
                    cmd.Parameters.Add("@Details", SqlDbType.Structured);

                tvpParameter.TypeName =
                    "dbo.AuditAssetClassificationSummaryDetailType";

                tvpParameter.Value = detailsTable;



                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditAssetClassificationSummary()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        // Other Provision 
        public DataSet GetAuditOtherProvision(int kvssId,
    string financialYear)
        {
            DataSet ds = new DataSet();

            DBFactoryMSSQL objDBAccess = new DBFactoryMSSQL();

            try
            {
                objDBAccess.OpenConnection();

                objDBAccess.CreateCommand(
                    "USP_GetAuditOtherProvision",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    kvssId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    financialYear);

                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditOtherProvision"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return ds;
        }





        public DataTable SaveAuditOtherProvision(
            AuditorOtherProvisionSaveRequest request,
            long userId)
        {
            DataTable dt = new DataTable();

            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_Save_AuditOtherProvision",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@Id",
                    DBFactoryParameterType.Int,
                    request.Id);

                objDBAccess.AddParameterToCommand(
                    "@KVSSId",
                    DBFactoryParameterType.Int,
                    request.KVSSId);

                objDBAccess.AddParameterToCommand(
                    "@FinancialYear",
                    DBFactoryParameterType.VARCHAR,
                    request.FinancialYear);

                objDBAccess.AddParameterToCommand(
                    "@HeaderId",
                    DBFactoryParameterType.Int,
                    request.HeaderId);

                objDBAccess.AddParameterToCommand(
                    "@Provision",
                    DBFactoryParameterType.Float,
                    request.Provision);

                objDBAccess.AddParameterToCommand(
                    "@ProvisionForAuditFees",
                    DBFactoryParameterType.Float,
                    request.ProvisionForAuditFees);

                objDBAccess.AddParameterToCommand(
                    "@ProvisionForTaxes",
                    DBFactoryParameterType.Float,
                    request.ProvisionForTaxes);

                objDBAccess.AddParameterToCommand(
                    "@ProvisionForGratuity",
                    DBFactoryParameterType.Float,
                    request.ProvisionForGratuity);

                objDBAccess.AddParameterToCommand(
                    "@PLLeaveEncashmentProvision",
                    DBFactoryParameterType.Float,
                    request.PLLeaveEncashmentProvision);

                objDBAccess.AddParameterToCommand(
                    "@ProvisionForBadDebts",
                    DBFactoryParameterType.Float,
                    request.ProvisionForBadDebts);

                objDBAccess.AddParameterToCommand(
                    "@ProvisionForOverdueInterest",
                    DBFactoryParameterType.Float,
                    request.ProvisionForOverdueInterest);

                objDBAccess.AddParameterToCommand(
                    "@IsDraft",
                    DBFactoryParameterType.Int,
                    request.IsDraft ? 1 : 0);

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.BigInt,
                    userId);

                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditOtherProvision()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }


        #region Added By Narpat Kumawat MPR Audit       

        public DataSet SaveAuditorLiabilityAndIncomeMaster(List<AuditorLiabilityAndIncomeMasterModel> model)
        {
            DataSet ds = new DataSet();


            try
            {
                objDBAccess.OpenConnection();
                foreach (var item in model)
                {
                    SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorliabilityAndIncomeMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                    objDBAccess.AddParameterToCommand("@AuditorliabilityAndIncomeId", DBFactoryParameterType.BigInt, item.AuditorliabilityAndIncomeId);
                    objDBAccess.AddParameterToCommand("@MasterId", DBFactoryParameterType.BigInt, item.MasterId);
                    objDBAccess.AddParameterToCommand("@OpeningBalance", DBFactoryParameterType.Float, item.OpeningBalance);
                    objDBAccess.AddParameterToCommand("@Debit", DBFactoryParameterType.Float, item.Debit);
                    objDBAccess.AddParameterToCommand("@Credit", DBFactoryParameterType.Float, item.Credit);
                    objDBAccess.AddParameterToCommand("@ClosingBalance", DBFactoryParameterType.Float, item.ClosingBalance);
                    objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Int, item.IsPermanent);
                    objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, item.KVSSId);
                    objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, item.FinYearId);
                    objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                    ds = objDBAccess.GetDataSet();
                }

                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveAuditorLiabilityAndIncomeMaster"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet GetAuditorliabilityIncomeData(int KVSSId = 0, string FinYearId = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditorDataByKVSS", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetLiabilityIncomeData");
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, FinYearId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditorliabilityIncomeData(int KVSSId = " + KVSSId + ", int FinYearId = " + FinYearId + ")"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }
        public DataSet SaveAuditorAssestAndExpencesMaster(List<AuditorAssestExpencesMasterModel> model)
        {
            DataSet ds = new DataSet();

            try
            {
                objDBAccess.OpenConnection();
                foreach (var item in model)
                {
                    SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorAssestAndExpencesMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                    objDBAccess.AddParameterToCommand("@AuditorAssestAndExpencesId", DBFactoryParameterType.BigInt, item.AuditorAssestAndExpencesId);
                    objDBAccess.AddParameterToCommand("@MasterId", DBFactoryParameterType.BigInt, item.MasterId);
                    objDBAccess.AddParameterToCommand("@OpeningBalance", DBFactoryParameterType.Float, item.OpeningBalance);
                    objDBAccess.AddParameterToCommand("@Debit", DBFactoryParameterType.Float, item.Debit);
                    objDBAccess.AddParameterToCommand("@Credit", DBFactoryParameterType.Float, item.Credit);
                    objDBAccess.AddParameterToCommand("@ClosingBalance", DBFactoryParameterType.Float, item.ClosingBalance);
                    objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Int, item.IsPermanent);
                    objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, item.KVSSId);
                    objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, item.FinYearId);
                    objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                    ds = objDBAccess.GetDataSet();
                }

                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveAuditorAssestAndExpencesMaster"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet GetAuditorAssestExpencesData(int KVSSId = 0, string FinYearId = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditorDataByKVSS", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetAssestExpencesData");
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, FinYearId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditorAssestExpencesData(int KVSSId = " + KVSSId + ", int FinYearId = " + FinYearId + ")"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }

        public DataSet GetAuditorBankSummaryData(int KVSSId = 0, string FinYearId = "", int HeaderId = 0)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditorDataByKVSS", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetBankSummary");
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, FinYearId);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, HeaderId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditorBankAccountDetailData(int KVSSId = " + KVSSId + ", int FinYearId = " + FinYearId + ")"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }

        public DataSet GetAuditorBankReconciliationTabWise(int KVSSId = 0, string FinYearId = "", int headerId = 0)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditorBankReconciliationData", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetAllData");
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, FinYearId);
                //objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.NVarchar, TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.NVarchar, headerId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditorBankReconciliationTabWise(int KVSSId = " + KVSSId + ", int FinYearId = " + FinYearId + ")"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }

        public DataSet GetAuditorBankAccountDetailData(int KVSSId = 0, string FinYearId = "", int ParentHeaderId = 0)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditorDataByKVSS", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetBankAccountDetails");
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, FinYearId);
                objDBAccess.AddParameterToCommand("@ParentHeaderId", DBFactoryParameterType.BigInt, ParentHeaderId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "GetAuditorBankAccountDetailData(int KVSSId = " + KVSSId + ", int FinYearId = " + FinYearId + ")"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }

        public DataSet SaveAuditorBankReconciliation(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "IssuedCheques");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveAuditorBankReconciliation()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet SaveIssuedCheques(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "IssuedCheques");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveIssuedCheques()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveUnclearedCheques(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "UnclearedCheques");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveUnclearedCheques()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveBankInterest(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "BankInterest");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveBankInterest()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveDirectDeposits(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "DirectDeposits");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveDirectDeposits()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveBankCharges(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "BankCharges");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveBankCharges()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveDishonouredCheques(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "DishonouredCheques");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveDishonouredCheques()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataSet SaveBankAccountDetails(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationData", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "BankAccountDetails");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveBankAccountDetails()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet SaveBankReconciliationSummary(AuditorBankReconciliationModel model)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_SaveAuditorBankReconciliationMaster", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "BankReconciliationSummary");
                objDBAccess.AddParameterToCommand("@JsonData", DBFactoryParameterType.NVarchar, model.JsonData);
                objDBAccess.AddParameterToCommand("@CreatedBy", DBFactoryParameterType.Float, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@IsPermanent", DBFactoryParameterType.Bit, model.IsPermanent);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.BigInt, model.KVSSId);
                objDBAccess.AddParameterToCommand("@FinYearId", DBFactoryParameterType.NVarchar, model.FinYearId);
                objDBAccess.AddParameterToCommand("@TabNo", DBFactoryParameterType.Int, model.TabNo);
                objDBAccess.AddParameterToCommand("@BankId", DBFactoryParameterType.Int, model.BankId);
                ds = objDBAccess.GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.AuditorModel",
                    FunctionName = "SaveBankReconciliationSummary()"
                }, ex);

                return null;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        #endregion

        public DataSet GetAuditorBSHeaderMaster(int? tabId, int? kvssId, string financialYear)
        {
            DataSet ds = new DataSet();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditBSHeaderMaster", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@TabId", DBFactoryParameterType.Int, tabId.HasValue ? (object)tabId.Value : DBNull.Value);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, kvssId.HasValue ? (object)kvssId.Value : DBNull.Value);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, string.IsNullOrEmpty(financialYear) ? (object)DBNull.Value : financialYear);
                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetAuditorBSHeaderMaster()"
                    }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return ds;
        }

        public DataTable SaveAuditBalanceSheet(int kvssId, int tabId, string financialYear, long userId, DataTable details)
        {
            DataTable dt = new DataTable();
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_Save_AuditBalanceSheet", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, kvssId);
                objDBAccess.AddParameterToCommand("@TabId", DBFactoryParameterType.Int, tabId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                // Table-Valued Parameter
                SqlParameter tvpParameter = cmd.Parameters.Add("@BalanceSheetDetails", SqlDbType.Structured);
                tvpParameter.TypeName = "dbo.AuditBalanceSheetType";
                tvpParameter.Value = details;
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "SaveAuditBalanceSheet"
                    },
                    ex
                );
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        } 

        public DataSet GetBudgetDetails(int KVSSId, string financialYear)
        {
            DataSet ds = new DataSet();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_Get_AuditorBudgetDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.VARCHAR, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                ds = objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetBudgetDetails(int KVSSId, string financialYear)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return ds;
        } 

        public int SaveBudgetDetails(AuditorBudgetRequest request)
        {
            int Result = 0;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

            if (_LoggedInUser == null || request == null || request.KVSSId == 0)
            {
                return 0;
            }
            try
            {
                string financialYear = request.FinancialYear;
                int KVSSId = request.KVSSId;
                bool IsApprovedBudget = request.IsApprovedBudget;
                string AGMDate = request.AGMDate;
                string proposalNo = request.ProposalNumber;
                // TODO: 
                DataTable table = new DataTable();
                table.Columns.Add("ParticularId", typeof(int));
                table.Columns.Add("ApprovedBudgetAmount", typeof(decimal));

                foreach (var item in request.BudgetList)
                {
                    table.Rows.Add(
                        item.ParticularId,
                        item.ApprovedBudgetAmount
                    );
                }

                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_Save_AuditorBudgetDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.Int, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.Int, _LoggedInUser.RoleId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear);
                objDBAccess.AddParameterToCommand("@KVSSId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@IsApprovedBudget", DBFactoryParameterType.Bit, IsApprovedBudget);
                objDBAccess.AddParameterToCommand("@AGMDate", DBFactoryParameterType.VARCHAR, AGMDate);
                objDBAccess.AddParameterToCommand("@ProposalNumber", DBFactoryParameterType.NVarchar, proposalNo);

                SqlParameter parameter = cmd.Parameters.Add("@BudgetList", SqlDbType.Structured);
                parameter.TypeName = "dbo.AuditorBudgetTableType";
                parameter.Value = table;

                Result = Convert.ToInt32(objDBAccess.ExecuteScalarCommand());
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AuditorBudget", FunctionName = "SaveBudgetDetails" }, ex);

                Result = 0;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return Result;
        }

        public DataTable GetTradeAccountDetails(int KVSSId, string financialYear)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditTradeAccount", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear); 
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetTradeAccountDetails(int KVSSId, string financialYear)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }

        public DataTable GetProfitAndLossDetails(int KVSSId, string financialYear)
        {
            DataTable dt = new DataTable();
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            try
            {
                objDBAccess.OpenConnection();
        public DataTable GetAccountTabs(string tabGroupKey, string currentPageKey)
        {
            DataTable dt = new DataTable();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAuditProfitAndLoss", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.Int, KVSSId);
                objDBAccess.AddParameterToCommand("@FinancialYear", DBFactoryParameterType.VARCHAR, financialYear); 
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.AuditorModel", FunctionName = "GetProfitAndLossDetails(int KVSSId, string financialYear)" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }


        public DataTable GetAccountTabs(string tabGroupKey, string currentPageKey)

        {

            DataTable dt = new DataTable();

            try

            {

                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAccountTabs", DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand("@TabGroupKey", DBFactoryParameterType.NVarchar, tabGroupKey);

                objDBAccess.AddParameterToCommand("@CurrentPageKey", DBFactoryParameterType.NVarchar, currentPageKey);

                dt = objDBAccess.GetTable();

            }

            catch (Exception ex)

            {

                objILogger.ErrorHandle(

                    new ErrorLogEntity()

                    {

                        PageName = "Cooperative.Models.AuditorModel",

                        FunctionName = "GetAccountTabs(string tabGroupKey = '" + tabGroupKey + "', string currentPageKey = '" + tabGroupKey + "')"

                    },

                    ex);

            }

            finally

            {

                objDBAccess.CloseConnection();

            }

            return dt;

        }

        public List<AccountTabModel> GetAccountTabsList(string tabGroupKey, string currentPageKey)

        {

            List<AccountTabModel> tabs = new List<AccountTabModel>();

            try

            {

                DataTable dt = GetAccountTabs(tabGroupKey, currentPageKey);

                if (dt != null && dt.Rows.Count > 0)

                {

                    foreach (DataRow row in dt.Rows)

                    {

                        AccountTabModel tab = new AccountTabModel

                        {

                            TabId = Convert.ToInt32(row["TabId"]),

                            TabGroupKey = Convert.ToString(row["TabGroupKey"]),

                            PageKey = Convert.ToString(row["PageKey"]),

                            TabNameEnglish = Convert.ToString(row["TabNameEnglish"]),

                            TabNameHindi = Convert.ToString(row["TabNameHindi"]),

                            ActionUrl = Convert.ToString(row["ActionUrl"]),

                            DisplayOrder = Convert.ToInt32(row["DisplayOrder"]),

                            IsSelected = Convert.ToBoolean(row["IsSelected"])

                        };

                        tabs.Add(tab);

                    }

                }

            }

            catch (Exception ex)

            {

                objILogger.ErrorHandle(

                    new ErrorLogEntity()

                    {

                        PageName = "Cooperative.Models.AuditorModel",

                        FunctionName = "GetAccountTabsList"

                    },

                    ex);

            }

            return tabs;

        }

    }
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetAccountTabs", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@TabGroupKey", DBFactoryParameterType.NVarchar, tabGroupKey);
                objDBAccess.AddParameterToCommand("@CurrentPageKey", DBFactoryParameterType.NVarchar, currentPageKey);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetAccountTabs(string tabGroupKey = '" + tabGroupKey + "', string currentPageKey = '" + tabGroupKey + "')"
                    },
                    ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }

            return dt;
        }

        public List<AccountTabModel> GetAccountTabsList(string tabGroupKey, string currentPageKey)
        {
            List<AccountTabModel> tabs = new List<AccountTabModel>();
            try
            {
                DataTable dt = GetAccountTabs(tabGroupKey, currentPageKey);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        AccountTabModel tab = new AccountTabModel
                        {
                            TabId = Convert.ToInt32(row["TabId"]),
                            TabGroupKey = Convert.ToString(row["TabGroupKey"]),
                            PageKey = Convert.ToString(row["PageKey"]),
                            TabNameEnglish = Convert.ToString(row["TabNameEnglish"]),
                            TabNameHindi = Convert.ToString(row["TabNameHindi"]),
                            ActionUrl = Convert.ToString(row["ActionUrl"]),
                            DisplayOrder = Convert.ToInt32(row["DisplayOrder"]),
                            IsSelected = Convert.ToBoolean(row["IsSelected"])
                        };

                        tabs.Add(tab);
                    }
                }
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(
                    new ErrorLogEntity()
                    {
                        PageName = "Cooperative.Models.AuditorModel",
                        FunctionName = "GetAccountTabsList"
                    },
                    ex);
            }

            return tabs;
        }
    }


}



public class AuditorAssestExpencesMasterModel
    {
        public long AuditorAssestAndExpencesId { get; set; }
        public long MasterId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int IsPermanent { get; set; }
        public long KVSSId { get; set; }
        public string FinYearId { get; set; }
    }

    public class AuditorLiabilityAndIncomeMasterModel
    {
        public long AuditorliabilityAndIncomeId { get; set; }
        public long MasterId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal ClosingBalance { get; set; }
        public int IsPermanent { get; set; }
        public long KVSSId { get; set; }
        public string FinYearId { get; set; }
    }

    public class AuditorBankReconciliationModel
    {
        public string JsonData { get; set; }
        public bool IsPermanent { get; set; }
        public long KVSSId { get; set; }
        public string FinYearId { get; set; }
        public int TabNo { get; set; }
        public int BankId { get; set; }
    }

    public class AccountTabModel
    {
        public int TabId { get; set; }
        public string PageKey { get; set; }
        public string TabNameEnglish { get; set; }
        public string TabNameHindi { get; set; }
        public string TabGroupKey { get; set; }
        public string ActionUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsSelected { get; set; }
    }
}