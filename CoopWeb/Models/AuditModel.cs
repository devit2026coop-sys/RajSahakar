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
using System.Linq;
using System.Web.Mvc;

namespace Cooperative.Models
{
    public class AuditModel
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

        public AuditModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        public AuditModel()
        {
            objDBAccess = new DBFactoryMSSQL();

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

    }
     
}