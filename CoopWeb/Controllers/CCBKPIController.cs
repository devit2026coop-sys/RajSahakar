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
using System.Web.Mvc;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace Cooperative.Controllers
{
    [Error]
    [LogActionFilter]
    [CustomAuthentication]
    public class CCBKPIController : BaseController
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        CCBKPIModel _ccbKPIService = new CCBKPIModel(new FileLogger());

        [HttpGet]
        public ActionResult KPIFormCCB()
        {
            return View();
        }

        [HttpGet]
        public ActionResult KPIFormCCBBank()
        {
            return View();
        }


        #region Added By Narpat Kumawat Audit MPR Pages
        [HttpGet]
        public JsonResult GetCCBKPIHeadingData(string KPIFor = "", string actionType = "")
        {
            var response = new APIResponce();
            try
            {
                string headingData = "[]";
                var ds = _ccbKPIService.GetCCBHeaderData(KPIFor, actionType);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    headingData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                }

                response.Data = new
                {
                    headingData = headingData
                };

                response.Status = "200";
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "500";
                response.Message = "Internal Server Error.";
            }

            return Json(new { Result = response }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCCBDetails(string KPIFor = "", string actionType = "")
        {
            var response = new APIResponce();
            try
            {
                string ccbData = "[]";
                var ds = _ccbKPIService.GetCCBDetails(KPIFor, actionType);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0] != null)
                {
                    ccbData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                }

                response.Data = new
                {
                    ccbDetails = new
                    {
                        ccbData = ccbData,
                        currentMonth = DateTime.Now.AddMonths(-1).ToString("MMMM, yyyy")
                    },

                };

                response.Status = "200";
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "500";
                response.Message = "Internal Server Error.";
            }

            return Json(new { Result = response }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAuditorliabilityAndIncome(List<AuditorLiabilityAndIncomeMasterModel> model)
        {
            var response = new APIResponce();
            try
            {
                if (model == null || model.Count == 0)
                {
                    response.Status = "400";
                    response.Message = "No data found.";
                    return Json(new { Result = response });
                }

                var ds = _ccbKPIService.SaveAuditorLiabilityAndIncomeMaster(model);
                if (ds != null && ds.Tables.Count > 0)
                {
                    response.Data = new
                    {
                        resData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0])
                    };
                    response.Status = "200";
                    response.Message = "Success";
                }
                else
                {
                    response.Status = "500";
                    response.Message = "Data not saved.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "500";
                response.Message = ex.Message;
            }

            return Json(new { Result = response });
        }


        #endregion
    }
}
