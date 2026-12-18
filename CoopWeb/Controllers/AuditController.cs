using CoopDAL;
using Cooperative.DBConnector;
using Cooperative.Filters;
using Cooperative.Models;
using FactoryAndBoiler.Payment;
using iTextSharp.tool.xml.html;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace Cooperative.Controllers
{
    [Error]
    [LogActionFilter]
    [CustomAuthentication]
    public class AuditController : BaseController
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        AuditModel _auditService = new AuditModel(new FileLogger());
        SocietyModel _societyService = new SocietyModel(new FileLogger());
              
        public JsonResult GetBudgetDetails(int KVSSId, string financialYear)
        {
            try
            {
                string auditKVSSName = "";
                // If Session is null, assign the selected KVSS ID
                if (Session["KVSSId"] == null && KVSSId > 0)
                {
                    Session["KVSSId"] = KVSSId;
                }
                else
                {
                    // Otherwise, use the existing Session value
                    KVSSId = Convert.ToInt32(Session["KVSSId"]);
                    SocietyModel objMenuActionModel = new SocietyModel(new FileLogger());
                    DataTable DT = null;
                    DT = objMenuActionModel.ServiceGetSocietyNameById(KVSSId);
                    if (DT != null && DT.Rows.Count > 0)
                    {
                        auditKVSSName = Convert.ToString(DT.Rows[0]["SocietyName"]);
                    }
                    Session["AuditKVSSName"] = auditKVSSName;
                }

                // Financial Year Session
                if (Session["FinancialYear"] == null && !string.IsNullOrEmpty(financialYear))
                {
                    Session["FinancialYear"] = financialYear;
                }
                else if (Session["FinancialYear"] != null)
                {
                    financialYear = Convert.ToString(Session["FinancialYear"]);
                }

                // Pass KVSS ID to View
                ViewBag.KVSSId = Convert.ToInt32(Session["KVSSId"]);

                ViewBag.FinancialYear = Session["FinancialYear"];

                ViewBag.AuditKVSSName = Session["AuditKVSSName"];

                //AuditorModel auditorModel = new AuditorModel();
                //return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetBudgetDetails(KVSSId, financialYear));


                DataSet ds = new AuditModel().GetBudgetDetails(KVSSId, financialYear);

                var result = new
                {
                    DetailList = ds.Tables.Count > 0 ? csCommon.ConvertDataTableToDynamic(ds.Tables[0]) : new List<Dictionary<string, object>>(),

                    MasterList = ds.Tables.Count > 1 ? csCommon.ConvertDataTableToDynamic(ds.Tables[1]) : new List<Dictionary<string, object>>()
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    TabList = new List<Dictionary<string, object>>(),
                    HeaderList = new List<Dictionary<string, object>>(),
                    Message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
         
        [HttpGet]
        [ActionName("GetTradeAccountDetails")]
        public string GetTradeAccountDetails(int KVSSId, string financialYear)
        {
            AuditModel auditorModel = new AuditModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetTradeAccountDetails(KVSSId, financialYear));
        }

        [HttpGet]
        [ActionName("GetProfitAndLossDetails")]
        public string GetProfitAndLossDetails(int KVSSId, string financialYear)
        {
            AuditModel auditorModel = new AuditModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetProfitAndLossDetails(KVSSId, financialYear));
        }

    }
}
