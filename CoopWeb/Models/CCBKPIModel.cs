using CoopDAL;
using Cooperative.Controllers;
using Cooperative.DBConnector;
using Newtonsoft.Json;
using sun.security.util;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace Cooperative.Models
{
    public class CCBKPIModel
    {
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
        private DataTable dt;
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        public CCBKPIModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }

        public CCBKPIModel()
        {
            objDBAccess = new DBFactoryMSSQL();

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

        public DataSet GetCCBHeaderData(string KPIFor = "", string actionName = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetCCBKPIData", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, actionName);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, KPIFor);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.CCBKPIModel",
                    FunctionName = "GetCCBData()"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }

        public DataSet GetCCBDetails(string KPIFor = "", string actionName = "")
        {
            try
            {
                objDBAccess.OpenConnection();
                SqlCommand cmd = objDBAccess.CreateCommand("USP_GetCCBDetails", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@Action", DBFactoryParameterType.NVarchar, actionName);
                objDBAccess.AddParameterToCommand("@KPIFor", DBFactoryParameterType.NVarchar, KPIFor);
                objDBAccess.AddParameterToCommand("@MappingId", DBFactoryParameterType.BigInt, _LoggedInUser.UserRoleDeptMappingId);
                objDBAccess.AddParameterToCommand("@GCCID", DBFactoryParameterType.BigInt, _LoggedInUser.GccId);
                objDBAccess.AddParameterToCommand("@RoleId", DBFactoryParameterType.BigInt, _LoggedInUser.RoleId);
                return objDBAccess.GetDataSet();
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity()
                {
                    PageName = "Cooperative.Models.CCBKPIModel",
                    FunctionName = "GetCCBData()"
                }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return null;
        }


        #endregion
    }
}