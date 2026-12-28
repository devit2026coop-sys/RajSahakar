using Cooperative.Controllers;
using Cooperative.DBConnector;
using iTextSharp.text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using static Cooperative.Models.GCCServiceModel;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using org.w3c.dom.css;
using System.ComponentModel.Composition.Primitives;


namespace Cooperative.Models
{
    public class CoopMobileService
    {

        public string file_flag = "";
        public string debit_account = "";
        public string debit_amount = "";
        public string debit_ifsc = "";
        public string Payids = "", dir = "", FileName = "";
        public string debit_bank_name = "";
        public string merchantCode = "";
        public string lblErrorMessageOTP = "";
        public string PayfileName = "";
        int total_record = 0, InsertRpp = 0;
        double total_fileAmount = 0;
        private ILogger objILogger;


        private DBFactoryMSSQL objDBAccess;
        decimal CA_Amt = 0, SF_Amt = 0, TOPUP_Amt = 0, TotalCalcSize;
        csCommon Objsbm2 = new csCommon();
        public CoopMobileService()
        {
            objDBAccess = new DBFactoryMSSQL();

        }

        public sealed class CaptureRequest
        {
            public long userid { get; set; }
            public long UserRoleDeptMappingId { get; set; }
            public int Roleid { get; set; }
            public string InstitutionType { get; set; }
            public long SocietyId { get; set; }
            public int AddressDistrictId { get; set; }
            public int Revision { get; set; }
            public int CardCount { get; set; }
            public bool Declared { get; set; }
            public bool? FinalSubmit { get; set; }
            public int? CCB { get; set; }
            public decimal? OfficeLat { get; set; }
            public decimal? OfficeLon { get; set; }
            public string PhotoAgm { get; set; }
            public string PhotoNewspaper { get; set; }
            public string Remarks { get; set; }
            public List<MobileAnswer> Answers { get; set; }
            public List<MobileActivity> Activities { get; set; }
        }
        public sealed class MobileAnswer
        {
            public int RowNo { get; set; }
            public string FieldKey { get; set; }
            public string Answer { get; set; }
        }
        public sealed class MobileActivity
        {
            public int ActivityId { get; set; }
            public bool? IsSelected { get; set; }
            public string SinceDate { get; set; }
            public string OtherDetails { get; set; }
        }

        public static string CaptureResponse(object rows, string error = null)
        {
            return JsonConvert.SerializeObject(new[] { new { message = error ?? "success", status = error == null ? 0 : 1, data = rows ?? new object[0] } });
        }

        private static readonly string[] CaptureTypes = { "PACS", "KVSS", "PLDB", "CCB", "BHANDAR" };
        public string GetInstitutionTypes(CaptureRequest p)
        {
            if (p == null || p.userid <= 0 || p.UserRoleDeptMappingId <= 0 || p.Roleid <= 0)
                return CaptureResponse(null,"userid, UserRoleDeptMappingId and Roleid are required.");
            var context = System.Web.HttpContext.Current;
            //var user = context == null || context.Session == null ? null : context.Session[SessionIdentity.Admin] as UserEntity;
            //if (user == null) return CaptureResponse(null, "Login session required.");
            //if (p.userid != Convert.ToInt64(user.UserId) || p.UserRoleDeptMappingId != Convert.ToInt64(user.UserRoleDeptMappingId))
            //    return CaptureResponse(null,"Request does not match login session.");
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_CDC_MobileCapture", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, "GetInstitutionTypes");
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, p.userid);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, p.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@Roleid", DBFactoryParameterType.Int, p.Roleid);
                return CaptureResponse(objDBAccess.GetTable());
            }
            catch (SqlException ex)
            {
                if (ex.Number == 51000) return CaptureResponse(null, "Invalid login mapping.");
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public string GetStates(CaptureRequest p) { return RunCapture("GetStates",p); }
        public string GetFinancialYears(CaptureRequest p) { return RunCapture("GetFinancialYears",p); }
        public string GetGodownCapacities(CaptureRequest p) { return RunCapture("GetGodownCapacities",p); }
        public string GetFacilityTypes(CaptureRequest p) { return RunCapture("GetFacilityTypes",p); }
        public string GetDistricts(CaptureRequest p) { return RunCapture("GetDistricts", p); }
        public string GetCities(CaptureRequest p) { return RunCapture("GetCities",p); }
        public string GetCCBList(CaptureRequest p) { return RunCapture("GetCCBList",p); }
        public string GetSocieties(CaptureRequest p) { return RunCapture("GetSocieties",p); }
        public string GetInstitutionDetails(CaptureRequest p) { return RunCapture("GetInstitutionDetails",p); }
        public string GetFieldRules(CaptureRequest p) { return RunCapture("GetFieldRules",p); }
        public string SaveCommonInformation(CaptureRequest p) { return RunCapture("SaveCommonInformation",p); }
        private string RunCapture(string action, CaptureRequest p)
        {
            var context = System.Web.HttpContext.Current;
            var user = context == null || context.Session == null ? null : context.Session[SessionIdentity.Admin] as UserEntity;

            if (action == "GetInstitutionTypes")
            {
                if (p == null || p.userid <= 0 || p.UserRoleDeptMappingId <= 0 || p.Roleid <= 0)
                    return CaptureResponse(null, "userid, UserRoleDeptMappingId and Roleid are required.");
                if (user == null) return CaptureResponse(null, "Login session required.");
                if (p.userid != Convert.ToInt64(user.UserId) || p.UserRoleDeptMappingId != Convert.ToInt64(user.UserRoleDeptMappingId))
                    return CaptureResponse(null, "Request does not match login session.");
                p.InstitutionType = (p.InstitutionType ?? "").Trim().ToUpperInvariant();
                if (action == "GetCities" && p.AddressDistrictId <= 0) return CaptureResponse(null, "Select district.");
                if ((action == "GetSocieties" || action == "GetFieldRules" || action == "GetInstitutionDetails" || action == "SaveCommonInformation") && Array.IndexOf(CaptureTypes, p.InstitutionType) < 0)
                    return CaptureResponse(null, "Select institution type.");
                if ((action == "SaveCommonInformation" || action == "GetInstitutionDetails") && p.SocietyId <= 0)
                    return CaptureResponse(null, "Select society.");
            }
                var answers = new DataTable();
                answers.Columns.Add("RowNo", typeof(int));
                answers.Columns.Add("FieldKey", typeof(string));
                answers.Columns.Add("Answer", typeof(string));
                var activities = new DataTable();
                activities.Columns.Add("ActivityId", typeof(int));
                activities.Columns.Add("IsSelected", typeof(bool));
                activities.Columns.Add("SinceDate", typeof(DateTime));
                activities.Columns.Add("OtherDetails", typeof(string));
           
            if (action=="SaveCommonInformation")
            {
                if (p.Answers==null || p.Activities==null || !p.FinalSubmit.HasValue || p.Revision<0 || p.CardCount<0 || p.CardCount>100 || (p.FinalSubmit.Value && !p.Declared))
                    return CaptureResponse(null,"Check answers, activities, revision, card count and declaration.");
                if (p.OfficeLat.HasValue!=p.OfficeLon.HasValue || p.OfficeLat>90 || p.OfficeLat< -90 || p.OfficeLon>180 || p.OfficeLon< -180)
                    return CaptureResponse(null,"Invalid office coordinates.");
                if ((p.Remarks??"").Length>2000 || (p.PhotoAgm??"").Length>512 || (p.PhotoNewspaper??"").Length>512)
                    return CaptureResponse(null,"Remarks or document link too long.");
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach(var a in p.Answers)
                {
                    if(a==null || a.RowNo<0 || a.RowNo>p.CardCount || String.IsNullOrWhiteSpace(a.FieldKey) || String.IsNullOrWhiteSpace(a.Answer)
                        || !keys.Add(a.RowNo+"|"+a.FieldKey.Trim())) return CaptureResponse(null,"Invalid or duplicate answer.");
                    answers.Rows.Add(a.RowNo,a.FieldKey.Trim(),a.Answer.Trim());
                }
                var ids = new HashSet<int>();
                foreach(var a in p.Activities)
                {
                    if(a==null || !a.IsSelected.HasValue || a.ActivityId<=0 || !ids.Add(a.ActivityId)) return CaptureResponse(null,"Invalid or duplicate activity.");
                    object since = DBNull.Value;
                    if(!String.IsNullOrWhiteSpace(a.SinceDate))
                    {
                        DateTime date;
                        if(!DateTime.TryParseExact(a.SinceDate,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out date))
                            return CaptureResponse(null,"Use yyyy-MM-dd for SinceDate.");
                        since=date;
                    }
                    activities.Rows.Add(a.ActivityId,a.IsSelected.Value,since,CaptureText(a.OtherDetails));
                }
            }
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_CDC_MobileCapture", DBFactoryCommandType.PROCEDURE_COMMAND);
                cmd.Parameters.AddWithValue("@Action",action);
                cmd.Parameters.Add("@UserId",SqlDbType.BigInt).Value=p.userid;
                cmd.Parameters.Add("@UserRoleDeptMappingId",SqlDbType.BigInt).Value=p.UserRoleDeptMappingId;
                cmd.Parameters.Add("@Roleid",SqlDbType.Int).Value=p.Roleid;
                cmd.Parameters.AddWithValue("@DistrictId", Convert.ToInt32(user?.DistrictId ?? 0));
                cmd.Parameters.AddWithValue("@InstitutionType",p.InstitutionType);
                cmd.Parameters.AddWithValue("@SocietyId",p.SocietyId);
                cmd.Parameters.AddWithValue("@AddressDistrictId",p.AddressDistrictId);
                cmd.Parameters.AddWithValue("@Revision",p.Revision);
                cmd.Parameters.AddWithValue("@CardCount",p.CardCount);
                cmd.Parameters.AddWithValue("@Declared",p.Declared);
                cmd.Parameters.AddWithValue("@FinalSubmit",p.FinalSubmit.GetValueOrDefault());
                cmd.Parameters.AddWithValue("@CCB",(object)p.CCB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeLat",(object)p.OfficeLat ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeLon",(object)p.OfficeLon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhotoAgm",CaptureText(p.PhotoAgm));
                cmd.Parameters.AddWithValue("@PhotoNewspaper",CaptureText(p.PhotoNewspaper));
                cmd.Parameters.AddWithValue("@Remarks",CaptureText(p.Remarks));
                var values = cmd.Parameters.Add("@Answers",SqlDbType.Structured);
                values.TypeName="dbo.CaptureAnswerType";
                values.Value=answers;
                var selected = cmd.Parameters.Add("@ActivityDetails",SqlDbType.Structured);
                selected.TypeName="dbo.CaptureActivityIdType";
                selected.Value=activities;
                DataSet ds=objDBAccess.GetDataSet();
                if(ds==null || ds.Tables.Count==0) return CaptureResponse(null,"No database response.");
                if(action=="GetInstitutionDetails")
                {
                    if(ds.Tables.Count!=4 || ds.Tables[0].Rows.Count==0) return CaptureResponse(null,"Incomplete institution details.");
                    return CaptureResponse(new[] { new { Header=ds.Tables[0], Answers=ds.Tables[1], Documents=ds.Tables[2], Activities=ds.Tables[3] } });
                }
                if(action=="SaveCommonInformation")
                {
                    DataTable result=ds.Tables[ds.Tables.Count-1];
                    if(result.Rows.Count!=1 || !result.Columns.Contains("Revision")) return CaptureResponse(null,"Reload to verify save.");
                    return CaptureResponse(result);
                }
                return CaptureResponse(ds.Tables[0]);
            }
            catch(SqlException ex)
            {
                if(ex.Number==51000) return CaptureResponse(null,ex.Message);
                throw;
            }
            finally { objDBAccess.CloseConnection(); }
        }
        private static object CaptureText(string value)
        {
            return String.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        public string GetAuditCounts(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetCountSocietyAssignedToAuditor_v1", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.Int, obj.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, obj.FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, obj.DistrictId);
                objDBAccess.AddParameterToCommand("@Division_Id", DBFactoryParameterType.NVarchar, obj.DivisionId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, obj.Month);
                objDBAccess.AddParameterToCommand("@IsEmpanelledCA", DBFactoryParameterType.NVarchar, obj.IsEmpanelledCA);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "GetAuditCounts(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }

        public string getMemberInfo(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("getSocietyMemberInfo", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.Int, obj.SocietyId);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "getMemberInfo(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }

        public string saveGeotagInfo(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("saveSocietygeotagInfo", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.Int, obj.SocietyId);
                objDBAccess.AddParameterToCommand("@PresidentName", DBFactoryParameterType.NVarchar, obj.PresidentName);
                objDBAccess.AddParameterToCommand("@PresidentContact", DBFactoryParameterType.NVarchar, obj.PresidentContact);
                objDBAccess.AddParameterToCommand("@SecretaryName", DBFactoryParameterType.NVarchar, obj.SecretaryName);
                objDBAccess.AddParameterToCommand("@SecretaryContact", DBFactoryParameterType.NVarchar, obj.SecretaryContact);
                objDBAccess.AddParameterToCommand("@ChargeType", DBFactoryParameterType.NVarchar, obj.ChargeType);
                objDBAccess.AddParameterToCommand("@Status", DBFactoryParameterType.NVarchar, obj.Status);
                objDBAccess.AddParameterToCommand("@Latitude", DBFactoryParameterType.NVarchar, obj.Latitude);
                objDBAccess.AddParameterToCommand("@longitude", DBFactoryParameterType.NVarchar, obj.longitude);
                objDBAccess.AddParameterToCommand("@CaptureImage", DBFactoryParameterType.NVarchar, obj.CaptureImage);
                objDBAccess.AddParameterToCommand("@location", DBFactoryParameterType.NVarchar, obj.location);
                objDBAccess.AddParameterToCommand("@usertype", DBFactoryParameterType.NVarchar, obj.usertype);
                objDBAccess.AddParameterToCommand("@ssoid", DBFactoryParameterType.NVarchar, obj.insertbyssoid);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "saveGeotagInfo(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }

        public string blockbyDistrictId(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("blockbyDistrictId", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, obj.DistrictId);
                objDBAccess.AddParameterToCommand("@IsRural", DBFactoryParameterType.Int, obj.isRural);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "saveGeotagInfo(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }

        public string SocietiesbyBlockid(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("SocietiesbyBlockid", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@BlockId", DBFactoryParameterType.Int, obj.Blockid);
                objDBAccess.AddParameterToCommand("@isRural", DBFactoryParameterType.Int, obj.isRural);
                objDBAccess.AddParameterToCommand("@cityId", DBFactoryParameterType.Int, obj.cityId);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "saveGeotagInfo(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }

        public string GetAppversionByName(MobileServiceEntity obj)
        {

            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetAppversionByName", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@AppName", DBFactoryParameterType.Int, obj.appname);
                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


               
            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "GetAppversionByName(" + ex + ")" }, ex);

                // insert row values
                urldt.Rows.Add(new Object[]{
                                "Please try again",1,
                                "Please try again"
                                });
                json = COMMON_FUNCTION.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            return json;
        }


        public string GetAuditdetail(MobileServiceEntity obj)
        {
            string json = string.Empty;
            DataSet ds = new DataSet();
            var urldt = new System.Data.DataTable("tableName");
            urldt.Columns.Add("message", typeof(string));
            urldt.Columns.Add("status", typeof(int));
            urldt.Columns.Add("data", typeof(string));
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("GetAuditdetailAPI", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.NVarchar, obj.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@WhereCase", DBFactoryParameterType.NVarchar, obj.whereCase);
                objDBAccess.AddParameterToCommand("@FIN_YEAR_NAME", DBFactoryParameterType.NVarchar, obj.FIN_YEAR_NAME);
                objDBAccess.AddParameterToCommand("@District_Id", DBFactoryParameterType.NVarchar, obj.DistrictId);
                objDBAccess.AddParameterToCommand("@Month", DBFactoryParameterType.Int, obj.Month); //20-6-2025
                objDBAccess.AddParameterToCommand("@IsEmpanelledCA", DBFactoryParameterType.NVarchar, obj.IsEmpanelledCA);//20-6-2025
                objDBAccess.AddParameterToCommand("@filtertype", DBFactoryParameterType.NVarchar, obj.filtertype);

                ds = objDBAccess.GetDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    json = csCommon.DataTableToJSONString(ds.Tables[0]);
                    // create table
                    urldt.Rows.Add(new Object[]{
                                "success",0,
                               json
                                });

                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }
                else
                {
                    // insert row values
                    urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                    json = csCommon.DataTableToJSONString(urldt);
                    json = json.Replace("\"[", "[").Replace("]\"", "]");
                }


            }
            catch (Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "CoopMobileService", FunctionName = "GetAuditdetail(" + ex + ")" }, ex);
                urldt.Rows.Add(new Object[]{
                                "record not exists",1,
                                "record not exists"
                                });
                json = csCommon.DataTableToJSONString(urldt);
                json = json.Replace("\"[", "[").Replace("]\"", "]");
            }
            objDBAccess.CloseConnection();
            return json;
        }


    }

    public class MobileServiceEntity
    {

        public int userid { get; set; }
        public int? roleid { get; set; }

        public string FIN_YEAR_NAME { get; set; }

        public string DistrictId { get; set; }
        public string DivisionId { get; set; }
        public int Month { get; set; }
        public string IsEmpanelledCA { get; set; }

        public int UserRoleDeptMappingId { get; set; }

        public string whereCase { get; set; }

        public string filtertype { get; set; }

        public int SocietyId { get; set; }

        public string PresidentName { get; set; }
        public string PresidentContact { get; set; }
        public string SecretaryName { get; set; }
        public string SecretaryContact { get; set; }
        public string ChargeType { get; set; }
        public string Status { get; set; }
        public string Latitude { get; set; }
        public string longitude { get; set; }
        public string CaptureImage { get; set; }

        public string location { get; set; }

        public string Blockid { get; set; }

        public string usertype { get; set; }

        public string insertbyssoid { get; set; }

        public int isRural { get; set; }
        public int cityId { get; set; }

        public string appname { get; set; }


    }


}