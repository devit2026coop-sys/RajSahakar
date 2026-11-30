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
using static Cooperative.Models.KVSSAuditAccountModel;

namespace Cooperative.Controllers
{
    [Error]
    [LogActionFilter]
    [CustomAuthentication]
    public class KVSSAuditAccountController : BaseController
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        // GET: Auditor
        // ============================================
        // GET TRADING / PROFIT & LOSS ACCOUNT
        // ============================================

        private readonly string _connectionString =
            ConfigurationManager.ConnectionStrings[
                "wmsprod"
            ].ConnectionString;

        [HttpGet]
        public ActionResult KVSSDepreciationSchedule() 
        {
            int KVSSId = 0;
            string finYear = "";
            //
            Session["FinancialYear"] = "2025-26";
            Session["KVSSId"] = 1;
            //
            if (Session["FinancialYear"] != null)
            {
                finYear = Convert.ToString(Session["FinancialYear"]);
            }

            if (Session["KVSSId"] != null)
            {
                int.TryParse(
                    Convert.ToString(Session["KVSSId"]),
                    out KVSSId
                );
            }

            if (KVSSId <= 0)
            {
                return new HttpStatusCodeResult(
                    403, "Authorized society not selected."
                );
            }

            Session["KVSSAuthorizedSocietyId"] = KVSSId;

            ViewBag.SocietyId = KVSSId;
            ViewBag.FinancialYear = finYear;
            ViewBag.AuditKVSSName = Session["AuditKVSSName"];

            return View();
        }

        [HttpPost]
        [ActionName("SaveDepreciationSchedule")]
        public JsonResult SaveDepreciationSchedule(KVSSDepreciationSaveRequest model)
        {
            try
            {
                var loggedIn = (UserEntity)Session[SessionIdentity.Admin];
                if (loggedIn == null)
                    return Json(new { Success = false, Message = "Session expired." });

                var cookie = Request.Cookies[System.Web.Helpers.AntiForgeryConfig.CookieName];
                System.Web.Helpers.AntiForgery.Validate(cookie == null ? null : cookie.Value,
                    Request.Headers["RequestVerificationToken"]);

                int societyId;
                string fy = Convert.ToString(Session["FinancialYear"]);
                if (!int.TryParse(Convert.ToString(Session["KVSSAuthorizedSocietyId"]), out societyId)
                    || societyId <= 0 || model == null || model.SocietyId != societyId
                    || model.FinancialYear != fy || !System.Text.RegularExpressions.Regex.IsMatch(fy, @"^\d{4}-\d{2}$")
                    || model.SaveMode != "Next" || !ModelState.IsValid || model.Rows == null || model.Rows.Count == 0)
                    return Json(new { Success = false, Message = "Invalid society, financial year or request." });

                if (model.Rows.Any(r => r == null || r.AssetId <= 0 || r.OpeningWDV < 0 || r.AdditionsFull < 0
                    || r.AdditionsHalf < 0 || r.Sales < 0 || r.Sales > r.OpeningWDV + r.AdditionsFull + r.AdditionsHalf)
                    || model.Rows.Select(r => r.AssetId).Distinct().Count() != model.Rows.Count)
                    return Json(new { Success = false, Message = "Invalid asset amounts." });

                KVSSAuditAccountModel obj = new KVSSAuditAccountModel(new FileLogger());
                DataTable Dt = obj.SaveDepreciationSchedule(societyId, fy, model.Rows);
                if (Dt == null || Dt.Rows.Count == 0)
                    return Json(new { Success = false, Message = "Save procedure returned no result." });

                return Json(new
                {
                    Success = true,
                    EntryId = Convert.ToInt64(Dt.Rows[0]["EntryId"]),
                    EntryStatus = Convert.ToString(Dt.Rows[0]["EntryStatus"]),
                    Message = "Saved successfully."
                });
            }
            catch (System.Web.Mvc.HttpAntiForgeryException)
            {
                return Json(new { Success = false, Message = "Security token expired. Refresh page." });
            }
            catch (Exception ex)
            {
                Trace.TraceError("SaveDepreciationSchedule: " + ex);
                return Json(new { Success = false, Message = "Unable to save depreciation schedule." });
            }
        }



        [HttpGet]
        public ActionResult KVSSAuditAccount()
        {
            int? KVSSId = 0;
            string finYear = "";
            string auditKVSSName = "";
            if (Session["FinancialYear"] != null)
            {
                finYear = Convert.ToString(Session["FinancialYear"]);
            }
            if (Session["KVSSId"] != null && Convert.ToInt32(Session["KVSSId"]) > 0)
            {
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
            // IMPORTANT: This value MUST be populated by your authenticated society-selection flow.
            // Never trust a SocietyId supplied only by JavaScript.
            Session["KVSSAuthorizedSocietyId"] = KVSSId;
            var authorizedSocietyId = Session["KVSSAuthorizedSocietyId"];
            if (authorizedSocietyId == null || Convert.ToInt32(authorizedSocietyId) <= 0)
                return new HttpStatusCodeResult(403, "Authorized society not selected.");

            ViewBag.SocietyId = Convert.ToInt32(authorizedSocietyId);
            ViewBag.FinancialYear = finYear; // Replace with your reporting-FY selection.
            ViewBag.AuditKVSSName = Session["AuditKVSSName"];
            return View();
        }


        [HttpPost]
        [ActionName("GetDepreciationSchedule")]
        public JsonResult GetDepreciationSchedule(
            int societyId, string financialYear)
        {
            DataTable Dt = null;

            int authorizedSocietyId = 0;

            if (Session["KVSSAuthorizedSocietyId"] != null)
            {
                int.TryParse(
                    Convert.ToString(Session["KVSSAuthorizedSocietyId"]),
                    out authorizedSocietyId
                );
            }

            if (authorizedSocietyId <= 0 ||
                authorizedSocietyId != societyId ||
                string.IsNullOrWhiteSpace(financialYear))
            {
                return Json(new
                {
                    Success = false,
                    Message = "Invalid society or financial year."
                }, JsonRequestBehavior.AllowGet);
            }

            KVSSAuditAccountModel obj =
                new KVSSAuditAccountModel(new FileLogger());

            Dt = obj.GetDepreciationSchedule(
                authorizedSocietyId,
                financialYear
            );

            return Json(new
            {
                Success = true,
                DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(Dt)
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SaveAccount(KVSSAccountSaveRequest model)
        {
            try
            {
                var loggedIn = (UserEntity)Session[SessionIdentity.Admin];
                if (loggedIn == null)
                {
                    Response.StatusCode = 401;
                    return Json(new { Success = false, Message = "Session expired. Login again." });
                }

                // Required for AJAX POST: anti-forgery cookie + request header.
                System.Web.Helpers.AntiForgery.Validate(
                    Request.Cookies[System.Web.Helpers.AntiForgeryConfig.CookieName] == null
                        ? null
                        : Request.Cookies[System.Web.Helpers.AntiForgeryConfig.CookieName].Value,
                    Request.Headers["RequestVerificationToken"]);

                var selectedSociety = Session["KVSSAuthorizedSocietyId"];
                int societyId;
                if (selectedSociety == null ||
                    !int.TryParse(Convert.ToString(selectedSociety), out societyId))
                {
                    Response.StatusCode = 403;
                    return Json(new { Success = false, Message = "Society access denied." });
                }

                if (model.KVSSAuditAccountId != 1 && model.KVSSAuditAccountId != 2)
                {
                    Response.StatusCode = 400;
                    return Json(new { Success = false, Message = "Invalid account." });
                }
                if (String.IsNullOrWhiteSpace(model.FinancialYear) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(model.FinancialYear, @"^\d{4}-\d{2}$") ||
                    model.Details == null || model.Details.Count == 0 ||
                    (model.SaveMode != "Draft" && model.SaveMode != "Next"))
                {
                    Response.StatusCode = 400;
                    return Json(new { Success = false, Message = "Invalid financial year, save mode or details." });
                }
                if (!ModelState.IsValid)
                {
                    Response.StatusCode = 400;
                    return Json(new { Success = false, Message = "Invalid request data." });
                }

                var details = model.Details;
                var breakups = model.Breakups ?? new List<KVSSAccountSaveBreakup>();
                if (details.Any(x => x.ParticularId <= 0 || x.Amount < 0) ||
                    details.Select(x => x.ParticularId).Distinct().Count() != details.Count ||
                    breakups.Any(x => x.ParticularId <= 0 || x.Amount < 0 ||
                                       String.IsNullOrWhiteSpace(x.BreakupName) || x.BreakupName.Length > 300))
                {
                    Response.StatusCode = 400;
                    return Json(new { Success = false, Message = "Invalid particulars or breakup rows." });
                }

                long entryId;
                string entryStatus;
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("dbo.USP_SaveKVSSAuditAccount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 60;
                    cmd.Parameters.Add("@SocietyId", SqlDbType.Int).Value = societyId;
                    cmd.Parameters.Add("@FinancialYear", SqlDbType.VarChar, 10).Value = model.FinancialYear.Trim();
                    cmd.Parameters.Add("@KVSSAuditAccountId", SqlDbType.Int).Value = model.KVSSAuditAccountId;
                    cmd.Parameters.Add("@SaveMode", SqlDbType.VarChar, 10).Value = model.SaveMode;
                    cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = loggedIn.UserId;
                    cmd.Parameters.Add("@DetailsJson", SqlDbType.NVarChar, -1).Value = JsonConvert.SerializeObject(details);
                    cmd.Parameters.Add("@BreakupsJson", SqlDbType.NVarChar, -1).Value = JsonConvert.SerializeObject(breakups);
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) throw new Exception("Save procedure returned no result.");
                        entryId = Convert.ToInt64(reader["EntryId"]);
                        entryStatus = Convert.ToString(reader["EntryStatus"]);
                    }
                }
                return Json(new
                {
                    Success = true,
                    EntryId = entryId,
                    EntryStatus = entryStatus,
                    Message = model.SaveMode == "Next" ? "Saved. Moving to next account." : "Draft saved successfully."
                });
            }
            catch (System.Web.Mvc.HttpAntiForgeryException)
            {
                Response.StatusCode = 400;
                return Json(new { Success = false, Message = "Security token expired. Refresh page." });
            }
            catch (SqlException ex)
            {
                Trace.TraceError("KVSS SaveAccount SQL: " + ex);
                Response.StatusCode = 400;
                // Custom THROW messages from the stored procedure are safe validation messages.
                return Json(new
                {
                    Success = false,
                    Message = ex.Number >= 51000 && ex.Number < 51100
                    ? ex.Message : "Database error while saving account."
                });
            }
            catch (Exception ex)
            {
                Trace.TraceError("KVSS SaveAccount: " + ex);
                Response.StatusCode = 500;
                return Json(new { Success = false, Message = "Unable to save account." });
            }
        }


        // ============================================
        // COMMON SQL READER HELPERS
        // ============================================

        private static int GetInt(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return dr.IsDBNull(index)
                ? 0
                : Convert.ToInt32(dr.GetValue(index));
        }

        private static int? GetNullableInt(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return dr.IsDBNull(index)
                ? (int?)null
                : Convert.ToInt32(dr.GetValue(index));
        }

        private static long GetLong(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return dr.IsDBNull(index)
                ? 0L
                : Convert.ToInt64(dr.GetValue(index));
        }

        private static decimal GetDecimal(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return dr.IsDBNull(index)
                ? 0m
                : Convert.ToDecimal(dr.GetValue(index));
        }

        private static bool GetBool(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return !dr.IsDBNull(index) &&
                   Convert.ToBoolean(dr.GetValue(index));
        }

        private static string GetString(
            SqlDataReader dr, string column)
        {
            int index = dr.GetOrdinal(column);

            return dr.IsDBNull(index)
                ? string.Empty
                : Convert.ToString(dr.GetValue(index));
        }
    }
}
