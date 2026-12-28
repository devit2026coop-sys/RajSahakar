using Cooperative.Models;
using Cooperative.Filters;
using CoopDB;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace Cooperative.Controllers
{
    [Error]
    [OutputCache(Duration = 0, NoStore = true, VaryByParam = "*")]
    public class InstitutionCaptureController : BaseController
    {

        InstitutionCaptureModel objInstitutionModel = new InstitutionCaptureModel(new DBLogger());
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

        private long CurrentUserId
        {
            get { return _LoggedInUser == null ? 0L : Convert.ToInt64(_LoggedInUser.UserId); }
        }

        [HttpGet]
        public ActionResult InstitutionCapture(long? societyId = null, string eId = null, string mode = null)
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            if (String.Equals(mode, "v", StringComparison.OrdinalIgnoreCase))
                return OpenCaptureView(eId);
            ViewBag.SocietyId = societyId.GetValueOrDefault() > 0 ? societyId.ToString() : "";
            return View();
        }

        [HttpGet]
        public string GetInstitutionTypes()
        {
            if (CurrentUserId <= 0) throw new System.Web.HttpException(401, "Session expired.");
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(objInstitutionModel.GetInstitutionTypes());
        }

        [HttpGet]
        public string GetPacsList(string institutionType = "PACS")
        {
            if (CurrentUserId <= 0) throw new System.Web.HttpException(401, "Session expired.");
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(objInstitutionModel.GetPacsList(institutionType));
        }

        private ContentResult Result(object data)
        {
            return Content(JsonConvert.SerializeObject(data), "application/json");
        }

        [HttpGet]
        public ActionResult CommonDataCaptureView(string eId = null, string mode = null)
        {
            if (String.Equals(mode, "v", StringComparison.OrdinalIgnoreCase))
                return OpenCaptureView(eId);
            return View();
        }


        private ActionResult OpenCaptureView(string eId)
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            if (String.IsNullOrWhiteSpace(eId) || eId.Length > 1024)
                return new HttpStatusCodeResult(400);
            ViewBag.CaptureToken = eId.Trim();
            ViewBag.ReadOnlyCapture = true;
            return View("InstitutionCapture");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public JsonResult GetInstitutionCaptureViewData(string eId)
        {
            if (CurrentUserId <= 0 || String.IsNullOrWhiteSpace(eId) || eId.Length > 1024)
                return Json(new { Message = "Invalid link or expired session." });
            try
            {
                long id;
                using (var DB = new CoopEntities())
                {
                    string Ids = Convert.ToString(DB.GetDecrypt(eId.Trim()).FirstOrDefault());
                    if (!long.TryParse(Ids, out id) || id <= 0)
                        return Json(new { Message = "Invalid institution link." });
                }

                DataSet ds = objInstitutionModel.GetInstitutionCaptureViewData(id);
                if (ds == null || ds.Tables.Count != 5 || ds.Tables[0].Rows.Count != 1 ||
                    ds.Tables[1].Rows.Count != 1)
                    return Json(new { Message = "Saved details could not be loaded." });

                var key = ds.Tables[0].Rows[0];
                var row = ds.Tables[1].Rows[0];
                string type = Convert.ToString(key["InstitutionType"]);
                string society = Convert.ToString(key["SocietyId"]);
                if (Convert.ToString(row["InstitutionType"]).Trim().ToUpperInvariant() != type ||
                    (row.Table.Columns.Contains("SocietyId") && Convert.ToString(row["SocietyId"]) != society) ||
                    (row.Table.Columns.Contains("CommonInstitutionId") && Convert.ToString(row["CommonInstitutionId"]) != id.ToString()))
                    return Json(new { Message = "Record does not match the selected institution." });

                var header = row.Table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => row[c]);
                header["SocietyId"] = society;
                header["InstitutionType"] = type;
                var payload = new { Header = header, Answers = ds.Tables[2], Files = FileKeys(ds.Tables[3]), Activities = ds.Tables[4] };
                return Json(new { DataList = JsonConvert.SerializeObject(payload) });
            }
            catch (SqlException ex) when (ex.Number == 51000)
            {
                return Json(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                new DBLogger().ErrorHandle(new ErrorLogEntity
                {
                    PageName = "Cooperative.InstitutionCaptureController",
                    FunctionName = "GetInstitutionCaptureViewData"
                }, ex);

                return Json(new
                {
                    Message = Request.IsLocal && HttpContext.IsDebuggingEnabled
                        ? ex.GetBaseException().Message
                        : "Unable to open the saved institution."
                });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult GetInstitutionTrail(long commonInstitutionId)
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            if (commonInstitutionId <= 0) return new HttpStatusCodeResult(400);
            try
            {
                var rows = objInstitutionModel.GetInstitutionTrail(commonInstitutionId);
                return Result(new { Success = true, Rows = rows });
            }
            catch (SqlException ex) when (ex.Number == 51042)
            {
                return Result(new { Success = false, Message = "Record unavailable or access denied." });
            }
            catch (Exception ex)
            {
                new DBLogger().ErrorHandle(new ErrorLogEntity {
                    PageName = "Cooperative.InstitutionCaptureController",
                    FunctionName = "GetInstitutionTrail" }, ex);
                return Result(new { Success = false, Message = "Could not load the workflow trail." });
            }
        }

        [HttpPost]
        [ActionName("GETCDCList")]
        public string GETCDCList(string SearchText = "")
        {
            if (CurrentUserId <= 0) throw new System.Web.HttpException(401, "Session expired.");
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(objInstitutionModel.GETCDCList(SearchText));
        }

        [HttpPost]
        [ActionName("GETActionsList")]
        public string GETActionsList()
        {
            if (CurrentUserId <= 0) throw new System.Web.HttpException(401, "Session expired.");
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(objInstitutionModel.GETActionsList());
        }



        [HttpGet]
        public ActionResult GetInstitutionCapture(long societyId, string institutionType = "")
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            try
            {
                var ds = objInstitutionModel.GetInstitutionCapture(societyId, institutionType);
                if (ds != null && ds.Tables.Count == 1 && ds.Tables[0].Columns.Contains("ChooseType"))
                    return Result(new { ChooseType = true, Message = "Select Institution Type." });
                if (ds == null || ds.Tables.Count != 4 || ds.Tables[0].Rows.Count == 0)
                    return Result(new { Message = "Check the four result sets of USP_GetInstitutionCapture." });
                var row = ds.Tables[0].Rows[0];
                var header = ds.Tables[0].Columns.Cast<DataColumn>()
                    .ToDictionary(c => c.ColumnName, c => row[c]);
                header["InstitutionType"] = Convert.ToString(row["InstitutionType"]).Trim().ToUpperInvariant();
                return Result(new { Header = header, Answers = ds.Tables[1], Files = FileKeys(ds.Tables[2]), Activities = ds.Tables[3] });
            }
            catch (SqlException ex)
            {
                if (ex.Number != 51000) throw;
                return Result(new { ex.Message });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult SaveInstitutionCapture(InstitutionCaptureEntity _Entity)
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            if (_Entity == null || _Entity.SocietyId <= 0 || !Request.Form.AllKeys.Contains("Revision") ||
                !Request.Form.AllKeys.Contains("CardCount") || !Request.Form.AllKeys.Contains("FinalSubmit"))
                return Result(new { Message = "Incomplete request." });
            var created = new List<string>();
            bool databaseStarted = false;
            string institutionType = _Entity.InstitutionType;
            // Omitted field preserves the stored ID. An empty PACS selection clears it.
            _Entity.OfficeLat = _Entity.OfficeLon = null;
            string lat = Request.Form["OfficeLat"], lon = Request.Form["OfficeLon"];
            if (lat != null || lon != null)
            {
                decimal y, x;
                var style = System.Globalization.NumberStyles.AllowDecimalPoint | System.Globalization.NumberStyles.AllowLeadingSign;
                var culture = System.Globalization.CultureInfo.InvariantCulture;
                if (!decimal.TryParse(lat, style, culture, out y) ||
                    !decimal.TryParse(lon, style, culture, out x) ||
                    y < -90 || y > 90 || x < -180 || x > 180)
                    return Result(new { Message = "Invalid office coordinates." });
                _Entity.OfficeLat = y;
                _Entity.OfficeLon = x;
            }
            _Entity.CCB = null;
            if (String.Equals(institutionType, "PACS", StringComparison.OrdinalIgnoreCase)
                && Request.Form.AllKeys.Contains("CCB"))
            {
                string rawCcb = Request.Form["CCB"];
                int ccbId = 0;
                if (!String.IsNullOrWhiteSpace(rawCcb) &&
                    (!Int32.TryParse(rawCcb, out ccbId) || ccbId <= 0))
                    return Result(new { Message = "Invalid CCB selection." });
                _Entity.CCB = ccbId;
            }
            string answers = Request.Form["Answers"];
            if (!ModelState.IsValid || String.IsNullOrEmpty(institutionType) || institutionType.Length > 10 ||
                String.IsNullOrEmpty(answers) || answers.Length > 2500000 || Request.Files.Count > 2)
                return Result(new { Message = "Invalid form data." });
            try
            {
                string raw = Request.Form["ActivityDetails"];
                if (String.IsNullOrWhiteSpace(raw) || raw.Length > 2500000)
                    return Result(new { Message = "Missing or oversized activity list." });
                var items = JsonConvert.DeserializeObject<List<CaptureActivityInput>>(raw,
                    new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, MaxDepth = 5, DateParseHandling = DateParseHandling.None });
                if (items == null || items.Any(a => a == null || a.ActivityId <= 0 || !a.IsSelected.HasValue ||
                    (a.OtherDetails != null && a.OtherDetails.Length > 4000)) ||
                    items.Select(a => a.ActivityId).Distinct().Count() != items.Count)
                    return Result(new { Message = "Invalid or duplicate activity." });
                foreach (var item in items)
                {
                    if (item.IsSelected != true) { item.SinceDate = null; item.OtherDetails = null; }
                    DateTime date;
                    if (!String.IsNullOrWhiteSpace(item.SinceDate) && !DateTime.TryParseExact(item.SinceDate,
                        "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out date))
                        return Result(new { Message = "Invalid activity date." });
                }
                _Entity.Activities = items;
                var values = JsonConvert.DeserializeObject<List<CaptureValue>>(answers,
                    new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, MaxDepth = 5 });
                if (values == null || values.Count > 1000 || values.Any(v => v == null ||
                    String.IsNullOrWhiteSpace(v.FieldKey) || v.FieldKey.Length > 80 ||
                    String.IsNullOrWhiteSpace(v.Answer) || v.Answer.Length > 4000))
                    return Result(new { Message = "Check field values. Limit is 4000 characters per field." });

                var common = values.Where(x => x.RowNo == 0).ToList();
                if (common.Any(x => x.FieldKey == "c_addr_pin" &&
                    !System.Text.RegularExpressions.Regex.IsMatch(x.Answer.Trim(), "^[0-9]{6}$")))
                    return Result(new { Message = "Enter a six-digit PIN." });
                if (_Entity.FinalSubmit)
                {
                    if (!common.Any(x => (x.FieldKey == "c_functional" || x.FieldKey == "c_nonfunctional" ||
                        x.FieldKey == "c_liquidation") && x.Answer == "Yes"))
                        return Result(new { Message = "Select a functional status." });
                    if (institutionType == "BHANDAR" && !common.Any(x =>
                        (x.FieldKey == "BHANDAR_op" || x.FieldKey == "BHANDAR_op_no") && x.Answer == "Yes"))
                        return Result(new { Message = "Select the Bhandar operational status." });
                }

                if ((_Entity.Remarks ?? "").Length > 2000) return Result(new { Message = "Remarks exceed 2000 characters." });
                _Entity.PhotoAgm = _Entity.PhotoNewspaper = null;
                var files = new DataTable();
                files.Columns.Add("FieldKey", typeof(string));
                files.Columns.Add("Extension", typeof(string));
                files.Columns.Add("FileBytes", typeof(byte[]));
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];
                    string key = Request.Files.AllKeys[i];
                    if (file == null || file.ContentLength < 8 || file.ContentLength > 3145728 ||
                        (key != institutionType + "_agm_photo" && key != institutionType + "_agm_news"))
                        return Result(new { Message = "Invalid attachment or size above 3 MB." });
                    int fileSize = file.ContentLength;

                    if (files.Rows.Cast<DataRow>()
                        .Any(x => (string)x["FieldKey"] == key))
                    {
                        return Result(new
                        {
                            Message = "Duplicate document - " + key
                        });
                    }

                    byte[] bytes;

                    if (file.InputStream.CanSeek)
                    {
                        file.InputStream.Position = 0;
                    }

                    using (var ms = new MemoryStream())
                    {
                        file.InputStream.CopyTo(ms);
                        bytes = ms.ToArray();
                    }

                    if (bytes.Length != fileSize)
                    {
                        return Result(new
                        {
                            Message = "Incomplete file upload - " + key
                        });
                    }
                    string sig = BitConverter.ToString(bytes, 0, 8);
                    string ext = sig.StartsWith("FF-D8-FF") ? ".jpg" :
                        sig == "89-50-4E-47-0D-0A-1A-0A" ? ".png" :
                        sig.StartsWith("25-50-44-46-2D") && key.EndsWith("_news") ? ".pdf" : null;
                    if (ext == null) return Result(new { Message = "Use JPEG or PNG. Newspaper may also be PDF." });
                    files.Rows.Add(key, ext, bytes);
                }
                _Entity.Values = values;
                foreach (DataRow part in files.Rows)
                {
                    Directory.CreateDirectory(Server.MapPath(Storage));
                    string name = Guid.NewGuid().ToString("N") + (string)part["Extension"];
                    string physical = Server.MapPath(Storage + name);
                    string relative = DocumentUrl(_Entity.SocietyId, (string)part["FieldKey"]) + name;
                    using (var stream = new FileStream(physical, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        created.Add(physical);
                        byte[] content = (byte[])part["FileBytes"];
                        stream.Write(content, 0, content.Length);
                    }
                    if ((string)part["FieldKey"] == institutionType + "_agm_photo") _Entity.PhotoAgm = relative;
                    else _Entity.PhotoNewspaper = relative;
                }
                databaseStarted = true;
                int next = objInstitutionModel.InstitutionCaptureDetailsInsert(_Entity);
                return Result(new { Revision = next });
            }
            catch (JsonException) { return Result(new { Message = "Invalid answers." }); }
            catch (SqlException ex)
            {
                if (ex.Number != 51000) throw;
                databaseStarted = false; // validation THROW rolls back the save
                return Result(new { ex.Message });
            }
            catch (IOException) { return Result(new { Message = "Unable to store upload. Check storage availability." }); }
            catch (UnauthorizedAccessException) { return Result(new { Message = "Upload folder access denied." }); }
            finally
            {
                // A timeout can occur after COMMIT. Keep uncertain files for reconciliation.
                if (!databaseStarted)
                    foreach (string path in created)
                        try { System.IO.File.Delete(path); }
                        catch (Exception err) { System.Diagnostics.Trace.TraceError(err.Message); }
            }
        }

        private static object FileKeys(DataTable table)
        {
            return table.Rows.Cast<DataRow>().Select(r => new { FieldKey = Convert.ToString(r["FieldKey"]) }).ToArray();
        }

        private const string Storage = "~/App_Data/InstitutionCapture/";

        private static string DocumentUrl(long societyId, string field)
        {
            return "~/InstitutionCapture/Download?societyId=" +
                societyId.ToString(System.Globalization.CultureInfo.InvariantCulture) + "&field=" + field + "&file=";
        }

        [HttpGet]
        public ActionResult Download(long societyId, string field, string file = null)
        {
            if (CurrentUserId <= 0) return new HttpUnauthorizedResult();
            if (String.IsNullOrEmpty(field) || field.Length > 80) return HttpNotFound();
            var table = objInstitutionModel.Document(societyId, field);
            if (table.Rows.Count == 0) return HttpNotFound();
            var row = table.Rows[0];
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Cache.SetNoStore();
            string location = Convert.ToString(row["StoredPath"]);
            if (String.IsNullOrEmpty(location))
            {
                var legacy = row["FileBytes"] as byte[];
                if (file != null || legacy == null) return HttpNotFound();
                return File(legacy, "application/octet-stream", "AGM" + row["Extension"]);
            }
            string prefix = DocumentUrl(societyId, field);
            if (!location.StartsWith(prefix, StringComparison.Ordinal)) return HttpNotFound();
            string name = location.Substring(prefix.Length);
            if ((file != null && file != name) ||
                !System.Text.RegularExpressions.Regex.IsMatch(name,
                    @"\A[0-9a-f]{32}\.(jpg|png|pdf)\z")) return HttpNotFound();
            string path = Server.MapPath(Storage + name);
            if (!System.IO.File.Exists(path)) return HttpNotFound();
            return File(path, "application/octet-stream", "AGM" + Path.GetExtension(path));
        }
    }
}
