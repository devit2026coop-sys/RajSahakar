using CoopDAL;
using Cooperative.DBConnector;
using Cooperative.Controllers;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Cooperative.Models
{
    public class KVSSGeneralRequest
    {
        public int ReportId { get; set; }
        public int TabId { get; set; }
        public int? Revision { get; set; }
        public bool? IsDraft { get; set; }
        public string PreviousGrade { get; set; }
        public string ProposedGrade { get; set; }
        public KVSSMemberInput[] Members { get; set; }

        public bool Valid()
        {
            return ReportId > 0 && TabId > 0 && Revision.HasValue && Revision.Value >= 0
                && IsDraft.HasValue && (PreviousGrade ?? "").Length <= 500
                && (ProposedGrade ?? "").Length <= 500 && Members != null && Members.Length == 4
                && Members.All(m => m != null && m.Valid())
                && Members.Select(m => m.CategoryId).Distinct().Count() == 4;
        }
    }

    public class KVSSMemberInput
    {
        public int CategoryId { get; set; }
        public int? Opening { get; set; }
        public int? Added { get; set; }
        public int? Removed { get; set; }

        public bool Valid()
        {
            if (CategoryId <= 0 || !Opening.HasValue || !Added.HasValue || !Removed.HasValue)
                return false;
            long closing = (long)Opening.Value + Added.Value - Removed.Value;
            return Opening.Value >= 0 && Added.Value >= 0 && Removed.Value >= 0
                && closing >= 0 && closing <= int.MaxValue;
        }
    }

    public class RegistrationAnswer
    {
        public int QuestionId {get;set;}
        public bool? Answer {get;set;}
        public bool? Objection {get;set;}
        [StringLength(12)] public string ActionCode {get;set;}
        [StringLength(2000)] public string Remarks {get;set;}
    }
    public class RegistrationLicence
    {
        public int? LicenceId {get;set;}
        [StringLength(500)] public string OtherLicenceName {get;set;}
        public bool? IsAvailable {get;set;}
        [StringLength(200)] public string LicenceNumber {get;set;}
        public string IssueDate {get;set;}
        [StringLength(200)] public string ValidityPeriod {get;set;}
        [StringLength(500)] public string RenewalStatus {get;set;}
    }
    public class RegistrationRequest
    {
        public int ReportId {get;set;}
        public int TabId {get;set;}
        public int? Revision {get;set;}
        public bool? IsDraft {get;set;}
        public RegistrationAnswer[] Answers {get;set;}
        public RegistrationLicence[] Licences {get;set;}
        public bool Valid()
        {
            return ReportId>0 && TabId>0 && Revision.HasValue && Revision.Value>=0 && IsDraft.HasValue
                && Answers!=null && Answers.Length==5 && Answers.All(a=>a!=null && a.QuestionId>0)
                && Answers.Select(a=>a.QuestionId).Distinct().Count()==5
                && Licences!=null && Licences.Length>0 && Licences.All(l=>l!=null);
        }
    }

    public class KVSSAuditActionModel
    {
        private readonly DBFactoryMSSQL objDBAccess;
        private readonly ILogger objILogger;

        public KVSSAuditActionModel() : this(new DBLogger()) { }

        public KVSSAuditActionModel(ILogger logger)
        {
            objILogger = logger;
            objDBAccess = new DBFactoryMSSQL();
        }

        private int ReadValue(string column)
        {
            DataTable rows = objDBAccess.GetTable();
            if (rows == null || rows.Rows.Count != 1 || !rows.Columns.Contains(column) || rows.Rows[0].IsNull(column))
                throw new DataException("Missing result column " + column);
            return Convert.ToInt32(rows.Rows[0][column]);
        }

        public int GetOrCreateReportId(int requestId, int fYearId, long userId, string ssoId)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetOrCreateKVSSAuditAction", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@RequestId", DBFactoryParameterType.Int, requestId);
                objDBAccess.AddParameterToCommand("@FYearId", DBFactoryParameterType.Int, fYearId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                cmd.Parameters.Add("@SSO_ID", SqlDbType.NVarChar, 500).Value = ssoId;
                return ReadValue("ReportId");
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.KVSSAuditActionModel",
                    FunctionName = "USP_GetOrCreateKVSSAuditAction"
                }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public DataSet Get(int reportId, long userId)
        {
            return GetGeneral(reportId, userId);
        }

        public DataSet GetGeneral(int reportId, long userId)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetKVSSAuditorGeneralDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@ReportId", DBFactoryParameterType.Int, reportId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.KVSSAuditActionModel",
                    FunctionName = "USP_GetKVSSAuditorGeneralDetails"
                }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public int SaveGeneral(KVSSGeneralRequest input, long userId)
        {
            if (input == null || !input.Valid()) throw new ArgumentException("Invalid General tab.");
            var rows = new DataTable();
            foreach (string name in new[] { "CategoryId", "OpeningMembers", "AddedMembers", "RemovedMembers" })
                rows.Columns.Add(name, typeof(int));
            foreach (var m in input.Members)
                rows.Rows.Add(m.CategoryId, m.Opening.Value, m.Added.Value, m.Removed.Value);

            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_SaveKVSSAuditorGeneralDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@ReportId", DBFactoryParameterType.Int, input.ReportId);
                objDBAccess.AddParameterToCommand("@TabId", DBFactoryParameterType.Int, input.TabId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                objDBAccess.AddParameterToCommand("@Revision", DBFactoryParameterType.Int, input.Revision.Value);
                cmd.Parameters.Add("@IsDraft", SqlDbType.Bit).Value = input.IsDraft.Value;
                cmd.Parameters.Add("@PreviousGrade", SqlDbType.NVarChar, 500).Value = (object)input.PreviousGrade ?? DBNull.Value;
                cmd.Parameters.Add("@ProposedGrade", SqlDbType.NVarChar, 500).Value = (object)input.ProposedGrade ?? DBNull.Value;
                var members = cmd.Parameters.Add("@Members", SqlDbType.Structured);
                members.TypeName = "dbo.KVSSAuditorGeneralMemberRowType";
                members.Value = rows;
                return ReadValue("Revision");
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.KVSSAuditActionModel",
                    FunctionName = "USP_SaveKVSSAuditorGeneralDetails"
                }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        #region Registration
        public DataSet GetRegistration(int reportId,long userId)
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_GetKVSSAuditorRegistration", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@ReportId", DBFactoryParameterType.Int, reportId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.KVSSAuditActionModel",
                    FunctionName = "USP_GetKVSSAuditorRegistration"
                }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }

        public int SaveRegistration(RegistrationRequest input,long userId)
        {
            if (input == null || !input.Valid()) throw new ArgumentException("Invalid registration.");
            var answers=new DataTable();
            answers.Columns.Add("QuestionId",typeof(int));
            answers.Columns.Add("Answer",typeof(bool));
            answers.Columns.Add("Objection",typeof(bool));
            answers.Columns.Add("ActionCode",typeof(string));
            answers.Columns.Add("Remarks",typeof(string));
            foreach(var a in input.Answers)
                answers.Rows.Add(a.QuestionId,a.Answer,a.Objection,a.ActionCode,a.Remarks);

            var licences=new DataTable();
            licences.Columns.Add("LicenceId",typeof(int));
            licences.Columns.Add("OtherLicenceName",typeof(string));
            licences.Columns.Add("IsAvailable",typeof(bool));
            licences.Columns.Add("LicenceNumber",typeof(string));
            licences.Columns.Add("IssueDate",typeof(DateTime));
            licences.Columns.Add("ValidityPeriod",typeof(string));
            licences.Columns.Add("RenewalStatus",typeof(string));
            foreach(var l in input.Licences)
            {
                object issued=DBNull.Value;
                if(l.IsAvailable==true && !String.IsNullOrWhiteSpace(l.IssueDate))
                {
                    DateTime value;
                    if(!DateTime.TryParseExact(l.IssueDate,"yyyy-MM-dd",CultureInfo.InvariantCulture,
                        DateTimeStyles.None,out value)) throw new FormatException("Invalid issue date.");
                    issued=value;
                }
                licences.Rows.Add(l.LicenceId,l.OtherLicenceName,l.IsAvailable,l.LicenceNumber,issued,l.ValidityPeriod,l.RenewalStatus);
            }
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("dbo.USP_SaveKVSSAuditorRegistration", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@ReportId", DBFactoryParameterType.Int, input.ReportId);
                objDBAccess.AddParameterToCommand("@TabId", DBFactoryParameterType.Int, input.TabId);
                objDBAccess.AddParameterToCommand("@UserId", DBFactoryParameterType.BigInt, userId);
                objDBAccess.AddParameterToCommand("@Revision", DBFactoryParameterType.Int, input.Revision.Value);
                cmd.Parameters.Add("@IsDraft",SqlDbType.Bit).Value=input.IsDraft.Value;
                var q=cmd.Parameters.Add("@Answers",SqlDbType.Structured);
                q.TypeName="dbo.KVSSAuditorAnswerRows";
                q.Value=answers;
                var l=cmd.Parameters.Add("@Licences",SqlDbType.Structured);
                l.TypeName="dbo.KVSSAuditorLicenceRows";
                l.Value=licences;
                var output=cmd.Parameters.Add("@NewRevision",SqlDbType.Int);
                output.Direction=ParameterDirection.Output;
                cmd.ExecuteNonQuery();
                if(output.Value==null || output.Value==DBNull.Value) throw new DataException("Missing registration revision.");
                return Convert.ToInt32(output.Value);
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.Models.KVSSAuditActionModel",
                    FunctionName = "USP_SaveKVSSAuditorRegistration"
                }, ex);
                throw;
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
        }
        #endregion
    }
}
