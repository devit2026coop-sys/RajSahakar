using Cooperative.DBConnector;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using Cooperative.Controllers;

namespace Cooperative.Models
{
    public sealed class CaptureValue
    {
        public int RowNo { get; set; }
        public string FieldKey { get; set; }
        public string Answer { get; set; }
    }

    public sealed class CaptureActivityInput
    {
        public int ActivityId { get; set; }
        public bool? IsSelected { get; set; }
        public string SinceDate { get; set; }
        public string OtherDetails { get; set; }
    }

    public class InstitutionCaptureEntity
    {
        public long SocietyId { get; set; }
        public string InstitutionType { get; set; }
        public decimal? OfficeLat { get; internal set; }
        public decimal? OfficeLon { get; internal set; }
        public int? CCB { get; set; }
        public int Revision { get; set; }
        public int CardCount { get; set; }
        public bool Declared { get; set; }
        public bool FinalSubmit { get; set; }
        public List<CaptureActivityInput> Activities { get; internal set; }
        public List<CaptureValue> Values { get; internal set; }
        public string PhotoAgm { get; internal set; }
        public string PhotoNewspaper { get; internal set; }
        public string Remarks { get; set; }
    }

    public class InstitutionCaptureModel
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
 
        public InstitutionCaptureModel() : this(new DBLogger()) { }

        public InstitutionCaptureModel(ILogger logger)
        {
            if (logger == null) throw new ArgumentNullException("logger");
            objILogger = logger;
            objDBAccess = new DBFactoryMSSQL();
        }
        public DataTable GetInstitutionTypes()
        {
            try
            {
                objDBAccess.OpenConnection();

                SqlCommand cmd = objDBAccess.CreateCommand(
                    "USP_CDC_MobileCapture",
                    DBFactoryCommandType.PROCEDURE_COMMAND);

                objDBAccess.AddParameterToCommand(
                    "@Action",
                    DBFactoryParameterType.NVarchar,
                    "GetInstitutionTypes");

                objDBAccess.AddParameterToCommand(
                    "@UserId",
                    DBFactoryParameterType.BigInt,
                    _LoggedInUser.UserId);

                objDBAccess.AddParameterToCommand(
                    "@UserRoleDeptMappingId",
                    DBFactoryParameterType.BigInt,
                    _LoggedInUser.UserRoleDeptMappingId);

                objDBAccess.AddParameterToCommand(
                    "@Roleid",
                    DBFactoryParameterType.Int,
                    Convert.ToInt32(_LoggedInUser.RoleId));

                return objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.InstitutionCaptureModel",
                    FunctionName = "GetInstitutionTypes()"
                }, ex);

                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        public DataTable GetPacsList(string institutionType = "PACS")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetInstitutionCapturePacsList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@InstitutionType", DBFactoryParameterType.NVarchar, institutionType);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, Convert.ToInt32(_LoggedInUser.DistrictId));
                return objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "GetPacsList()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet GetInstitutionCaptureViewData(long commonInstitutionId)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetInstitutionCaptureViewData", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, Convert.ToInt32(_LoggedInUser.DistrictId));
                objDBAccess.AddParameterToCommand("@CommonInstitutionId", DBFactoryParameterType.BigInt, commonInstitutionId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "GetInstitutionCaptureViewData()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet GetInstitutionCapture(long societyId, string institutionType = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetInstitutionCapture", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, Convert.ToInt32(_LoggedInUser.DistrictId));
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.BigInt, societyId);
                objDBAccess.AddParameterToCommand("@InstitutionType", DBFactoryParameterType.NVarchar, institutionType ?? "");
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "GetInstitutionCapture()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataTable Document(long societyId, string field)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetInstitutionDocument", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, Convert.ToInt32(_LoggedInUser.DistrictId));
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.BigInt, societyId);
                objDBAccess.AddParameterToCommand("@Field", DBFactoryParameterType.NVarchar, field);
                return objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "Document()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public int InstitutionCaptureDetailsInsert(InstitutionCaptureEntity obj)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_SaveInstitutionCaptureWithActivities", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@DistrictId", DBFactoryParameterType.Int, Convert.ToInt32(_LoggedInUser.DistrictId));
                objDBAccess.AddParameterToCommand("@SocietyId", DBFactoryParameterType.BigInt, obj.SocietyId);
                objDBAccess.AddParameterToCommand("@InstitutionType", DBFactoryParameterType.NVarchar, obj.InstitutionType);
                objDBAccess.AddParameterToCommand("@Revision", DBFactoryParameterType.Int, obj.Revision);
                if (obj.OfficeLat.HasValue && obj.OfficeLon.HasValue)
                {
                    var lat = cmd.Parameters.Add("@OfficeLat", SqlDbType.Decimal);
                    var lon = cmd.Parameters.Add("@OfficeLon", SqlDbType.Decimal);
                    lat.Precision = lon.Precision = 10;
                    lat.Scale = lon.Scale = 7;
                    lat.Value = obj.OfficeLat.Value;
                    lon.Value = obj.OfficeLon.Value;
                }
                if (obj.CCB.HasValue)
                    objDBAccess.AddParameterToCommand("@CCB", DBFactoryParameterType.Int, obj.CCB.Value);
                objDBAccess.AddParameterToCommand("@CardCount", DBFactoryParameterType.Int, obj.CardCount);
                objDBAccess.AddParameterToCommand("@Declared", DBFactoryParameterType.Int, Convert.ToInt32(obj.Declared));
                objDBAccess.AddParameterToCommand("@FinalSubmit", DBFactoryParameterType.Int, Convert.ToInt32(obj.FinalSubmit));

                DataTable rows = new DataTable();
                rows.Columns.Add("RowNo", typeof(int));
                rows.Columns.Add("FieldKey", typeof(string));
                rows.Columns.Add("Answer", typeof(string));
                foreach (var v in obj.Values)
                    rows.Rows.Add(v.RowNo, v.FieldKey, v.Answer.Trim());

                var activityRows = new DataTable();
                activityRows.Columns.Add("ActivityId", typeof(int));
                activityRows.Columns.Add("IsSelected", typeof(bool));
                activityRows.Columns.Add("SinceDate", typeof(DateTime));
                activityRows.Columns.Add("OtherDetails", typeof(string));
                foreach (var item in obj.Activities)
                {
                    object since = String.IsNullOrWhiteSpace(item.SinceDate) ? (object)DBNull.Value :
                        DateTime.ParseExact(item.SinceDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                    object other = String.IsNullOrWhiteSpace(item.OtherDetails) ? (object)DBNull.Value : item.OtherDetails.Trim();
                    activityRows.Rows.Add(item.ActivityId, item.IsSelected.Value, since, other);
                }
                var activities = cmd.Parameters.Add("@ActivityDetails", SqlDbType.Structured);
                activities.TypeName = "dbo.CaptureActivityIdType";
                activities.Value = activityRows;

                var answers = cmd.Parameters.Add("@Answers", SqlDbType.Structured);
                answers.TypeName = "dbo.CaptureAnswerType";
                answers.Value = rows;
                cmd.Parameters.Add("@PhotoAgm", SqlDbType.NVarChar, 512).Value = (object)obj.PhotoAgm ?? DBNull.Value;
                cmd.Parameters.Add("@PhotoNewspaper", SqlDbType.NVarChar, 512).Value = (object)obj.PhotoNewspaper ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 2000).Value = (object)obj.Remarks ?? DBNull.Value;

                DataTable result = objDBAccess.GetTable();
                return Convert.ToInt32(result.Rows[0]["Revision"]);
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "InstitutionCaptureDetailsInsert()" }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataTable GetInstitutionTrail(long commonInstitutionId)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetInstitutionTrail", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@CommonInstitutionId", DBFactoryParameterType.BigInt, commonInstitutionId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, _LoggedInUser.UserId);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                var table = objDBAccess.GetTable();
                if (table == null) throw new InvalidOperationException("Trail query returned no table.");
                return table;
            }
            finally { objDBAccess.CloseConnection(); }
        }

        public DataTable GETCDCList(string SearchText = "")
        {
            var dt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("sp_GETCommonDataCaptureFormationList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@SearchText", DBFactoryParameterType.NVarchar, SearchText);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "GETCommonDataCaptureFormationList()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }

        public DataTable GETActionsList()
        {
            var dt = new DataTable();
            try
            {
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("sp_GETCommonDataCaptureActionsList", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@UserRoleDeptMappingId", DBFactoryParameterType.Int, _LoggedInUser.UserRoleDeptMappingId);
                dt = objDBAccess.GetTable();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Models.InstitutionCaptureModel", FunctionName = "GETActionsList()" }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return dt;
        }

    }

}
