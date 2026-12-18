using CoopDAL;
using Cooperative.DBConnector;
using Cooperative.Filters;
using Cooperative.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Cooperative.Controllers
{
    [Error]
    [LogActionFilter]
    [CustomAuthentication]
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
    public class KVSSAuditActionController : BaseController
    {
        private readonly KVSSAuditActionModel model =
            new KVSSAuditActionModel();

        // Logged In User
        private long CurrentUserId
        {
            get
            {
                var user = Session[SessionIdentity.Admin] as UserEntity;

                return user == null
                    ? 0L
                    : Convert.ToInt64(user.UserId);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OpenReport(int requestId, int fYearId)
        {
            var user = Session[SessionIdentity.Admin] as UserEntity;
            long userId = CurrentUserId;
            if (user == null || userId <= 0)
                return new HttpStatusCodeResult(403);

            string ssoId = Convert.ToString(user.SSOID).Trim();
            if (string.IsNullOrWhiteSpace(ssoId) || ssoId.Length > 500)
                return new HttpStatusCodeResult(403);

            if (!ModelState.IsValid || requestId <= 0 || fYearId <= 0)
                return new HttpStatusCodeResult(400, "Invalid assignment or financial year.");

            try
            {
                int reportId = model.GetOrCreateReportId(requestId, fYearId, userId, ssoId);
                if (reportId <= 0)
                    return new HttpStatusCodeResult(500, "No valid report ID returned.");

                return RedirectToAction("GeneralInformation", new { reportId = reportId });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 51001) return new HttpStatusCodeResult(403);
                if (ex.Number == 51003) return new HttpStatusCodeResult(400, "Invalid financial year.");
                throw;
            }
        }

        [HttpGet]
        public ActionResult GeneralInformation(int reportId = 0)
        {
            long userId = CurrentUserId;
            if (userId <= 0) return new HttpStatusCodeResult(403);
            if (!ModelState.IsValid || reportId <= 0)
                return new HttpStatusCodeResult(400, "Open the report from the assigned KVSS list.");

            try
            {
                DataSet ds = model.Get(reportId, userId);
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return HttpNotFound();

                if (ds.Tables.Count < 3 || ds.Tables[1].Rows.Count == 0 || ds.Tables[2].Rows.Count != 4)
                    return new HttpStatusCodeResult(500, "Check tab master and four active member categories.");

                string initial = JsonConvert.SerializeObject(new
                {
                    Header = ds.Tables[0],
                    Tabs = ds.Tables[1],
                    Members = ds.Tables[2]
                }, new JsonSerializerSettings
                {
                    StringEscapeHandling = StringEscapeHandling.EscapeHtml
                });
                return View("GeneralInformation", (object)initial);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 51001) return new HttpStatusCodeResult(403);
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveGeneral(KVSSGeneralRequest input)
        {
            long id = CurrentUserId;
            if (id <= 0) return new HttpStatusCodeResult(403);
            if (!ModelState.IsValid || input == null || !input.Valid())
                return Json(new { Error = "Check the grades and all four member rows." });
            try
            {
                int next = model.SaveGeneral(input, id);
                return Json(new { Revision = next });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 51001) return new HttpStatusCodeResult(403);
                if (ex.Number == 51002) return Json(new { Error = "Another save was made. Reload before editing." });
                if (ex.Number == 51004) return Json(new { Error = "Check the tab and member categories." });
                throw;
            }
        }

        #region Registration
        [HttpPost,ValidateAntiForgeryToken]
        public ActionResult GetRegistration(int reportId)
        {
            long userId=CurrentUserId;
            if(userId<=0) return new HttpStatusCodeResult(403);
            if(!ModelState.IsValid || reportId<=0) return new HttpStatusCodeResult(400);
            try
            {
                var ds=model.GetRegistration(reportId,userId);
                if(ds==null || ds.Tables.Count!=4 || ds.Tables[0].Rows.Count!=1 ||
                   ds.Tables[1].Rows.Count!=5 || ds.Tables[2].Rows.Count==0)
                    return Json(new {Error="Check registration question and licence masters."});
                return Content(JsonConvert.SerializeObject(new {
                    State=ds.Tables[0], Answers=ds.Tables[1], Fixed=ds.Tables[2], Extra=ds.Tables[3]
                }),"application/json");
            }
            catch(SqlException ex)
            {
                if(ex.Number==51001) return new HttpStatusCodeResult(403);
                if(ex.Number==51004) return Json(new {Error="Registration is disabled."});
                throw;
            }
        }

        [HttpPost,ValidateAntiForgeryToken]
        public ActionResult SaveRegistration(RegistrationRequest input)
        {
            long userId=CurrentUserId;
            if(userId<=0) return new HttpStatusCodeResult(403);
            if(!ModelState.IsValid || input==null || !input.Valid())
                return Json(new {Error="Please check the registration fields."});
            try { return Json(new {Revision=model.SaveRegistration(input,userId)}); }
            catch(FormatException) { return Json(new {Error="Check the licence issue date."}); }
            catch(SqlException ex)
            {
                if(ex.Number==51001) return new HttpStatusCodeResult(403);
                if(ex.Number==51002) return Json(new {Error="Report changed in another window. Reload before editing."});
                if(ex.Number==51004) return Json(new {Error="Check required answers, licence names and numbers."});
                throw;
            }
        }
        #endregion
    }
}
