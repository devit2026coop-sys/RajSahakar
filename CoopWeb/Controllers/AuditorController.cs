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
    public class AuditorController : BaseController
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        AuditorModel _auditorService = new AuditorModel(new FileLogger());
        SocietyModel _societyService = new SocietyModel(new FileLogger());
        // GET: Auditor
        #region Auditor
        [HttpGet]
        public ActionResult Auditor()
        {
            UserModel OBJUser = new UserModel(new FileLogger());
            bool Result = OBJUser.IsUserAuthenticate(_LoggedInUser.UserId, _LoggedInUser.RoleId);

            if (Result == false)
            {
                return Redirect(String.Format("/Error/UnAuthorizeAccess401"));
            }
            else
            {
                ViewBag.Title = PageTitleMetaSetting.SetPageTitle(PageTitleFactory.Auditor, (Request.Cookies[SessionIdentity.Culture]).Value);
                ViewBag.BreadCrumbPath = new MasterModel(new DBLogger()).GetBreadCrumb((Request.Cookies[SessionIdentity.Culture]).Value);
            }
            return View();
        }


        //[HttpPost]
        //[ActionName("SaveSmsFormat")]
        //public JsonResult MenuSmsActionInsert(AuditorModel _Model)
        //{
        //    ModelState.Remove("UpdationDate"); ModelState.Remove("Createdate");
        //    if (!ModelState.IsValid)
        //        return Json(JsonModelError.Get(ModelState.Values));

        //    return Json(_Model.AddSmsFormat());
        //}

        [HttpGet]
        [ActionName("AuditorList")]
        public string GetAllAuditor(string WhereClause = "")
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());

            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetAllAuditor(WhereClause));
        }

        [HttpGet]
        [ActionName("GetAuditUplodedDocument")]
        public JsonResult GetAuditUplodedDocument(string Id)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            var data = objAuditormaster.GetAuditUplodedDocument(Id);

            DocumentListEntity finalData = new DocumentListEntity();

            if (data == null || data.Rows.Count == 1)
                return Json(finalData);

            var temp = data.AsEnumerable().Select(m => new
            {
                UploadTypeEnglish = m.Field<string>("UploadTypeEnglish"),
                UploadtypeHindi = m.Field<string>("UploadtypeHindi"),
                UploadFileName = m.Field<string>("UploadFileName"),
                DocumentType = m.Field<string>("UploadFileName").Split(new char[] { '.' }).LastOrDefault()
            });
            List<string> _documentTypes = null;
            if (temp.Count() > 0)
            {
                _documentTypes = temp.Select(s => s.DocumentType).Distinct().ToList();
            }
            finalData.DocumentTypes = _documentTypes;
            finalData.DocumentList = new List<DocumentDescriptionEntity>();

            if (_documentTypes != null && _documentTypes.Count() == 0)
                return Json(finalData);

            foreach (var item in temp)
            {
                if (finalData.DocumentList.Where(n => n.DocumentNameEnglish == item.UploadTypeEnglish).Count() == 0)
                {
                    DocumentDescriptionEntity obj = new DocumentDescriptionEntity();
                    obj.DocumentNameEnglish = item.UploadTypeEnglish;
                    obj.DocumentNameHindi = item.UploadtypeHindi;
                    List<DocumenTypeDetailEntity> _documenTypeDetail = new List<DocumenTypeDetailEntity>();

                    foreach (var item2 in _documentTypes)
                    {
                        _documenTypeDetail.Add(new DocumenTypeDetailEntity()
                        {
                            DocumentType = item2,
                            URL = item2.Equals(item.DocumentType) ? item.UploadFileName : string.Empty
                        });
                    }

                    finalData.DocumentList.Add(obj);
                    finalData.DocumentList.Where(n => n.DocumentNameEnglish.Equals(item.UploadTypeEnglish)).First().DocumenTypeDetails = _documenTypeDetail;
                }
                else if (finalData.DocumentList.Where(n => n.DocumentNameEnglish.Equals(item.UploadTypeEnglish) && n.DocumenTypeDetails.Where(s => s.DocumentType.Equals(item.DocumentType) && s.URL.Equals(string.Empty)).Count() == 1).Count() == 1)
                {
                    finalData.DocumentList.Where(n => n.DocumentNameEnglish.Equals(item.UploadTypeEnglish)).First().DocumenTypeDetails.Where(s => s.DocumentType.Equals(item.DocumentType)).First().URL = item.UploadFileName;
                }
            }


            return Json(finalData, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        [ActionName("GetSocietyAuditDataByFinYearId")]
        public string GetSocietyAuditDataByFinYearId(string SocietyIdENC, string FinYearId)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            DataSet DT = objAuditormaster.GetSocietyAuditDataByFinYearId(SocietyIdENC, FinYearId);
            return JsonConvert.SerializeObject(DT, Newtonsoft.Json.Formatting.Indented);

        }

        [HttpPost]
        [ActionName("GetCentralCategoryListForAudit")]
        public string CentralCategoryListForAudit()
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            DataTable DT = objAuditormaster.CentralCategoryListForAudit(_LoggedInUser.LevelId);
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(DT);

        }

        [HttpPost]
        [ActionName("GetSocietyAuditDataByRoleFinYearId")]
        public JsonResult GetSocietyAuditDataByRoleFinYearId(DataPagingModel Details, string FinYearId)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            DataTable DT = objAuditormaster.GetSocietyAuditDataByRoleFinYearId(ref Details, int.Parse(FinYearId));
            return Json(new { DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(DT), DataPaging = Details }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region AuditorRequest
        [HttpGet]
        public ActionResult AuditorRequest()
        {
            UserModel OBJUser = new UserModel(new FileLogger());
            bool Result = OBJUser.IsUserAuthenticate(_LoggedInUser.UserId, _LoggedInUser.RoleId);
            Result = true;
            if (Result == false)
            {
                return Redirect(String.Format("/Error/UnAuthorizeAccess401"));
            }
            else
            {
                ViewBag.Title = PageTitleMetaSetting.SetPageTitle(PageTitleFactory.AuditorRequest, (Request.Cookies[SessionIdentity.Culture]).Value);
                ViewBag.BreadCrumbPath = new MasterModel(new DBLogger()).GetBreadCrumb((Request.Cookies[SessionIdentity.Culture]).Value);
            }
            return View();
        }

        [HttpPost]
        [ActionName("SaveAuditorRequest")]
        public string SaveAuditor(AuditorRequestEntity _Model)
        {
            ModelState.Remove("CreationDate"); ModelState.Remove("UpdationDate"); ModelState.Remove("UpdatedBy");

            _Model.SSO_ID = _LoggedInUser.SSOID;
            if (!ModelState.IsValid)
                return JsonModelError.Get(ModelState.Values);

            _Model.OtpValEnc = _Model.OtpValEnc.ToString().Replace(' ', '+');
            _Model.OtpValEnc = _Model.OtpValEnc.ToString().Replace(' ', '+');
            _Model.OtpValEnc = _Model.OtpValEnc.ToString().Replace(' ', '+');

            if (_Model.OtpVal != COMMON_FUNCTION.Decrypt(_Model.OtpValEnc))
            {
                return "-5";
            }

            AuditorModel objAuditorModel = new AuditorModel(new DBLogger());


            return objAuditorModel.AddAuditorRequest(_Model).ToString();
        }

        [HttpPost]
        [ActionName("GetAuditorList")]
        public string GetAuditorList(string WhereClause = "")
        {
            if (WhereClause == "")
            {
                WhereClause = " AND SSO_ID='" + _LoggedInUser.SSOID + "' ";
            }

            //SSORoleUserMapping.SSOWSSoapClient ssoclient = new SSORoleUserMapping.SSOWSSoapClient();
            //ssoclient.RoleUserMapping("RAJMANDI.TEST", "Test@1234", objTraderBrokerEntity.SSOID.ToString().ToUpper().Trim(), "TD", "ADD");


            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetAuditorList(WhereClause));
        }

        [HttpPost]
        [ActionName("SendOtp")]
        public string SendOtp(string MobNo)
        {
            Random random = new Random();
            var ran = random.Next(1000, 10000);
            string Responce = string.Empty;
            EsanchaarController Obj = new EsanchaarController();
            string MobileNo = System.Web.HttpContext.Current.Session[SessionIdentity.OditerMobile].ToString();
            if (MobileNo != "")
                Responce = Obj.SendSMS("", ran.ToString(), new List<string>() { MobileNo }, 1);
            else
                Responce = Obj.SendSMS("", ran.ToString(), new List<string>() { MobNo }, 1);
            if (Responce == "200")
            {
                Responce += "#" + COMMON_FUNCTION.Encrypt(ran.ToString());
            }
            else
                Responce = "OTP could not send please try after some time.";
            return Responce;
        }

        [HttpPost]
        [ActionName("GetHouseAuditReport")]
        public string GetHouseAuditReport(string Year, string DistrictId)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetHouseAuditReport(Year, DistrictId));
        }
        [HttpPost]
        [ActionName("GetNotHouseAuditReport")]
        public string GetNotHouseAuditReport(string Year, string DistrictId, string SaveStatus)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetNotHouseAuditReport(Year, DistrictId, SaveStatus));
        }

        [HttpPost]
        [ActionName("GetAuditYearList")]
        public string GetAuditYearList()
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetAuditYearList());
        }

        [HttpGet]
        public ActionResult UploadAuditByAuditor()
        {
            return View();
        }


        [HttpPost]
        [ActionName("GetSocietyListAssignedToAuditor")]
        public string GetSocietyListAssignedToAuditor(string FYearId)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            string SSO_ID = _LoggedInUser.SSOID.ToString();
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetSocietyListAssignedToAuditor(SSO_ID, FYearId));
        }


        [HttpPost]
        [ActionName("AuditLiatByAuditor")]
        public string AuditLiatByAuditor(string FYearId)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            string SSO_ID = _LoggedInUser.SSOID.ToString();
            return COMMON_FUNCTION.DataTableToJSONString(objAuditormaster.GetSocietyListAssignedToAuditor(SSO_ID, FYearId));
        }

        [HttpPost]
        [ActionName("AuditorUploadAuditFile")]
        public int AuditorUploadAuditFile(SocietyAuditorAssigmentEntity _Model)
        {
            SocietyModel objSocietyModel = new SocietyModel(new DBLogger());
            AuditorModel AuditorModel = new AuditorModel(new DBLogger());

            int Result = 0;
            Result = _Model.Id;

            if (_Model.IsPermanentSave)
                objSocietyModel.PermanentsaveSocietyAuditorAssigments(Result);

            if (Result > 0)
            {
                string fileName = string.Empty;
                string pathString = "~/Content/AuditReport/";
                string FileList = string.Empty;
                List<UploadFileDetailSocietyInspectorAssignmentEntity> lst = new List<UploadFileDetailSocietyInspectorAssignmentEntity>();
                string ResolutionPDF = "";
                string AuditorAssignFilePath = "";
                foreach (string files in Request.Files)
                {
                    HttpPostedFileBase file = Request.Files[files];
                    fileName = Guid.NewGuid().ToString().Replace("/", "").Replace("-", "").ToUpper() + Path.GetExtension(file.FileName);
                    file.SaveAs(Path.Combine(Server.MapPath(pathString), fileName));
                    UploadFileDetailSocietyInspectorAssignmentEntity obj = new UploadFileDetailSocietyInspectorAssignmentEntity();

                    string[] stringSplitter = files.Split('β');
                    if (stringSplitter.Length >= 3)
                    {
                        if (stringSplitter[1] == "-2")
                        {
                            ResolutionPDF = "../Content/AuditReport/" + fileName;
                        }
                        else if (stringSplitter[1] == "-3")
                        {
                            AuditorAssignFilePath = "../Content/AuditReport/" + fileName;
                        }
                        else
                        {
                            obj.SocietyInspectorAssignId = Result;
                            obj.UploadTypeId = stringSplitter[2].ToLower() == "na" ? Convert.ToInt32(stringSplitter[1]) : -1;
                            obj.UploadFileName = fileName;
                            obj.UploadExtraFileTitle = stringSplitter[2];
                            obj.IsActive = true;
                            obj.IsDelete = false;
                            obj.CreateBy = Convert.ToInt32(_LoggedInUser.UserId);
                            obj.DocumentType = stringSplitter[0];
                            lst.Add(obj);
                        }
                    }
                }//_Model.Id != 0 &&

                AuditorModel.SaveAuditStartEndDate(_Model.AuditStartDate, _Model.AuditEndDate, Result, _Model.FeeDate, _Model);

                if (lst.Count > 0)
                {
                    Result = objSocietyModel.AuditorAssignmentFilesInsert(lst);
                }


                return Result;
            }
            else
            {
                return Result;
            }

        }

        #endregion

        [HttpPost]
        [ActionName("SaveAuditOrder")]
        public string SaveAuditOrder(AuditOrderEntity _Entity)
        {
            AuditorModel obj = new AuditorModel();
            if (_LoggedInUser.LevelId == 3)
                _Entity.PlaceId = _LoggedInUser.DistrictId;
            else if (_LoggedInUser.LevelId == 2)
                _Entity.PlaceId = _LoggedInUser.DivisionId;
            else if (_LoggedInUser.LevelId == 1)
                _Entity.PlaceId = 6;


            _Entity.SSOId = _LoggedInUser.SSOID;
            _Entity.CreatedBy = _LoggedInUser.UserId;
            _Entity.LevelId = _LoggedInUser.LevelId;

            return obj.SaveAuditOrder(_Entity);



        }

        #region Order_Report_UMESH


        [HttpGet]
        public string GetOrderListReport(string OrderNo, int Flag = 0)
        {
            AuditorModel obj = new AuditorModel(new DBLogger());
            //PLDBLoan objLoan = new PLDBLoan(new DBLogger());
            return COMMON_FUNCTION.DataTableToJSONString(obj.GetOrderauditorListReport(OrderNo, Flag));
        }


        [HttpPost]
        public JsonResult GetOrderListReport_V1(DataPagingModel Details, string OrderNo, string fIYear, string ListType = "D", int Flag = 0)
        {
            AuditorModel obj = new AuditorModel(new DBLogger());
            DataTable DT = obj.GetOrderauditorListReport_V1(ref Details, OrderNo, fIYear, Flag);
            return Json(new { DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(DT), DataPaging = Details }, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public string GoForDeleteresion(string OrderNo, string DeleteResions)
        {
            string result;
            AuditorModel obj = new AuditorModel(new DBLogger());
            result = obj.DeleteWithresionSave(OrderNo, DeleteResions);
            return result;

        }
        [HttpGet]
        public ActionResult UploadAuditByDepartment()
        {
            return View();
        }
        [HttpPost]
        public string UserSocietyDataForAuditRPT()
        {
            CitizenModel objMenuActionModel = new CitizenModel(new FileLogger());

            DataTable DT = objMenuActionModel.SocietyListForAuditRPT(Convert.ToInt32(_LoggedInUser.UserId), _LoggedInUser.SSOID);
            return COMMON_FUNCTION.DataTableToJSONString(DT);
        }
        #endregion
        [HttpGet]
        public ActionResult EmpanelledAudit()
        {
            var date = DateTime.Now.AddYears(-3).ToString("dd/MM/yyyy");
            ViewBag.RegstrationDate = date;
            ViewBag.Title = PageTitleMetaSetting.SetPageTitle(PageTitleFactory.Auditor, (Request.Cookies[SessionIdentity.Culture]).Value);
            ViewBag.BreadCrumbPath = new MasterModel(new DBLogger()).GetBreadCrumb((Request.Cookies[SessionIdentity.Culture]).Value);
            return View();
        }

        [HttpGet]
        public ActionResult EmpanelledAudit1()
        {
            var date = DateTime.Now.AddYears(-3).ToString("dd/MM/yyyy");
            ViewBag.RegstrationDate = date;
            ViewBag.Title = PageTitleMetaSetting.SetPageTitle(PageTitleFactory.Auditor, (Request.Cookies[SessionIdentity.Culture]).Value);
            ViewBag.BreadCrumbPath = new MasterModel(new DBLogger()).GetBreadCrumb((Request.Cookies[SessionIdentity.Culture]).Value);
            return View();
        }

        [HttpGet]
        public ActionResult EmpanelledAuditApprovalProcess()
        {
            var date = DateTime.Now.AddYears(-3).ToString("dd/MM/yyyy");
            ViewBag.RegstrationDate = date;
            ViewBag.Title = PageTitleMetaSetting.SetPageTitle(PageTitleFactory.Auditor, (Request.Cookies[SessionIdentity.Culture]).Value);
            ViewBag.BreadCrumbPath = new MasterModel(new DBLogger()).GetBreadCrumb((Request.Cookies[SessionIdentity.Culture]).Value);
            return View();
        }


        [HttpPost]
        public string UploadEmpanelledAuditFile()
        {
            string fileName = string.Empty;
            if (Request.Files != null && Request.Files.Count > 0)
            {
                try
                {

                    string fileDirectory = Server.MapPath("~/Content/EmpanelledAuditFile");

                    if (!System.IO.Directory.Exists(fileDirectory))
                    {
                        System.IO.Directory.CreateDirectory(fileDirectory);
                    }
                    foreach (string files in Request.Files)
                    {
                        HttpPostedFileBase file = Request.Files[files];
                        fileName = Guid.NewGuid().ToString().Replace("/", "").Replace("-", "").ToUpper() + Path.GetExtension(file.FileName);

                        file.SaveAs(Path.Combine(fileDirectory, fileName));
                        //MemberData[0].Photo = fileName;
                    }
                }
                catch (System.Exception ex)
                {
                    return "";
                }
            }

            return fileName;

        }
        [HttpPost]
        // [ValidateInput(true)]
        [ValidateInputAttribute(true)]
        public JsonResult SaveAuditEmpanelled(AuditEmpanelledModel ApplicationModel)
        {
            string result = "";
            AuditorModel obj = new AuditorModel(new FileLogger());
            result = obj.InsertAuditEmpanelled(ApplicationModel);
            return Json(new { Result = result }, JsonRequestBehavior.AllowGet);
        }
        //DataPagingModel Details
        [HttpPost]
        [ActionName("GetAuditEmpanelledDetails")]
        public JsonResult GetAuditEmpanelledDetails()
        {
            DataTable Dt = null;
            AuditorModel obj = new AuditorModel(new FileLogger());
            Dt = obj.GetAuditEmpanelledDetails();
            return Json(new { DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(Dt) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ActionName("GetAuditEmpanelledDetailsById")]
        public JsonResult GetAuditEmpanelledDetailsById(int AuditEmpanelledID)
        {
            DataSet Dt = null;
            AuditorModel obj = new AuditorModel(new FileLogger());
            Dt = obj.GetAuditEmpanelledDetailsByID(AuditEmpanelledID);
            return Json(new { DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(Dt) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetAuditEmpanelledList(DataPagingModel Details)
        {
            AuditorModel obj = new AuditorModel(new FileLogger());
            DataTable DT = obj.GetAuditEmpanelledList(ref Details);
            return Json(new { DataList = COMMON_FUNCTION.DataTableToJSONWithJSONNet(DT), DataPaging = Details }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public string GetTransactionFinalStatus(string AuditorId, string EMitraAppRequestID, string SERICEID, string UniqueId = "0")
        {

            //EMitraAppRequestID = "172413";  //12345678
            CitizenModel objCitizenModel = new CitizenModel(new DBLogger());
            SocietyRegistrationEntity objSocietyRegistrationEntity = new SocietyRegistrationEntity();
            if (_LoggedInUser.UserType == "K")
            {
                objSocietyRegistrationEntity.UserType = _LoggedInUser.UserType;
                objSocietyRegistrationEntity.SocietyIDEnc = AuditorId;
                objSocietyRegistrationEntity.EMitraAppRequestID = EMitraAppRequestID;
                objSocietyRegistrationEntity.ServicesId = int.Parse(SERICEID);
                objSocietyRegistrationEntity.UniqueId = int.Parse(UniqueId);
            }
            else
            {
                objSocietyRegistrationEntity.SSOID = _LoggedInUser.SSOID;
                objSocietyRegistrationEntity.UserType = _LoggedInUser.UserType;
                objSocietyRegistrationEntity.SocietyIDEnc = AuditorId;
                objSocietyRegistrationEntity.ServicesId = int.Parse(SERICEID);
                objSocietyRegistrationEntity.EMitraAppRequestID = EMitraAppRequestID;
            }
            EmitraModelFactory OBJ = new EmitraModelFactory(new DBLogger());
            var returnvalue = OBJ.VerifyTransaction(objSocietyRegistrationEntity);
            return "";
        }

        [HttpPost]
        public JsonResult DeleteAuditEmpanelledDetails(int Id, string Type)
        {
            AuditorModel objAuditormaster = new AuditorModel(new FileLogger());
            string result = objAuditormaster.DeleteAuditEmpanelledDetails(Id, Type);
            return Json(new { result = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public string ExportAuditEmpanelled(DataPagingModel Details)

        {
            string result = "";
            string OrderNo = "";
            try
            {

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                if (_LoggedInUser == null)
                {
                    return null;
                }


                Details.PageNumber = 1;
                Details.IsAllRecords = true;
                AuditorModel obj = new AuditorModel(new FileLogger());
                DataTable DT = obj.GetAuditEmpanelledList(ref Details);


                System.Text.StringBuilder sb = new System.Text.StringBuilder();


                string devFontSize = "17px";
                string fontSize = "font-size: 13px;";

                sb.Append("<div style='padding-left:20px;padding-right:20px;padding-top:50px'>");
                sb.Append("<table style='width: 100%;height: 100%; margin-left:50px;margin-top:50px;margin-right:50px'>");
                //sb.Append("<tr><td style='padding: 15px 15px 0px 15px; text-align: center; height: 109px'>");
                //sb.Append("<img style='width:90px;' src='" + Server.MapPath("~/Content/Images/cert_form_logo.png") + "'/>");
                //sb.Append("</td></tr>");           
                sb.Append("<tr><td style='padding: 8px 35px 0px 15px; text-align: center;  height: 20px;'>");
                sb.Append("<label style='font-size:20px;'> कार्यालय- रजिस्ट्रार, सहकारी समितियॉं राजस्थान ,जयपुर </label>");
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'> ");
                sb.Append(" भाग 'क' ");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center;'> ");
                sb.Append(" चार्टर्ड अकाउंटेंट का पैनल 2021-24 ");
                sb.Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td ><br/>");

                sb.Append("<table cellpadding='5' cellspacing='0' border='1''>");


                sb.Append("<tr>");
                sb.Append("<th style='text-align:left;font-size:10px;'> क्र सं.  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> फर्म का नाम  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> फर्म का पता  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> ICAI संस्थान का पंजीयन क्रमांक  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> ICAI संस्थान का पंजीयन दिनांक  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> फोन नम्बर  </th>");
                //sb.Append("<th style='text-align:left;font-size:10px;'> पार्टनर्स की संख्या </th>");
                //sb.Append("<th style='text-align:left;font-size:10px;'> ब्रांच का पता  </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> RBI पैनल यूनिक कोड </th>");
                sb.Append("<th style='text-align:left;font-size:10px;'> एम्पैनलमेंट नम्बर </th>");
                sb.Append("</tr>");

                int i = 1;
                foreach (DataRow dr in DT.Rows) // search whole table
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:10px;'> " + (i++) + " </td>");
                    sb.Append("<td  style='text-align:left;font-size:10px;'> " + dr["ApplicantNameEn"].ToString() + " </td>");
                    sb.Append("<td  style='text-align:left;font-size:10px;'> " + dr["FirmAddress"].ToString() + " </td>");
                    sb.Append("<td style='text-align:left;font-size:10px;'> " + dr["RegistrationNo"].ToString() + " </td>");
                    sb.Append("<td style='text-align:left;font-size:10px;'> " + dr["RegDate1"].ToString() + " </td>");
                    sb.Append("<td style='text-align:left;font-size:10px;'> " + dr["MobileNo"].ToString() + " </td>");
                    //sb.Append("<td style='text-align:left;font-size:10px;'> " + dr["TotalParter"].ToString() + " </td>");
                    //sb.Append("<td  style='text-align:left;font-size:10px;'> " + dr["BranchAddress"].ToString() + " </td>");
                    sb.Append("<td style='text-align:left;font-size:10px;'> " + dr["RBICode"].ToString() + " </td>");
                    sb.Append("<td  style='text-align:left;font-size:10px;'> " + dr["EmpanelledNo"].ToString() + " </td>");
                    sb.Append("</tr>");

                }

                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</div>");
                System.Text.StringBuilder sb1 = new System.Text.StringBuilder();
                ////sb1.Append(UnicodeToKrutidev.FindAndReplaceKrutidev(sb.ToString().Replace("<br>", "<br/>"), true, devFontSize));

                //GenerateAuditEmpanelledCertificate(Details, "");

                //sb1.Append(UnicodeToKrutidev.FindAndReplaceKrutidev(sb.ToString().Replace("<br>", "<br/>"), true));
                //var bytes = COMMON_FUNCTION.GePDFBytes(sb1, "Landscape");
                //string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                return sb.ToString().Replace("<br>", "<br/>");

            }
            catch (System.Exception ex)
            {
                DBLogger objDBLogger = new DBLogger();
                objDBLogger.ErrorHandle(new ErrorLogEntity() { PageName = "Cooperative.Controller.Auditor", FunctionName = "ExportAuditEmpanelled(DataPagingModel Details)" }, ex);
                result = "Error";
            }
            return null;
        }

        [HttpPost]
        public void GenerateAuditEmpanelledCertificate(DataPagingModel Details, string Auditors, string TXN)
        {
            //= new DataPagingModel();
            AuditorModel obj = new AuditorModel(new FileLogger());
            DataTable DT = obj.GetAuditEmpanelledList(ref Details);


            DataTable dt = new DataTable();

            string actId = "1";
            string lbl_Registraionno = "COOP/2021/JAIPUR/201670";
            string devFontSize = "17px";
            string fontSize = "font-size: 13px;";
            string[] AuditorId = Auditors.Split(',');
            string sNoL = "फा. (45) सविरा / एम्पैनलमेंट / 2024-27";
            bool isGeneratePDF = false;
            string esignfiles = "";
            esignfiles = "";
            int count = 0;

            foreach (DataRow dr in DT.Rows) // search whole table
            {
                if (AuditorId.Contains(dr["AuditEmpanelledId"].ToString()))
                {
                    isGeneratePDF = false;
                    StringBuilder sb = new StringBuilder();
                    sb.Append("<div style='padding-left:20px;padding-right:20px;padding-top:20px'>");
                    sb.Append("<table style='width: 100%;height: 100%; margin-left:50px;margin-top:20px;margin-right:50px'>");
                    //sb.Append("<tr><td style='padding: 15px 15px 0px 15px; text-align: center; height: 109px'>");
                    //sb.Append("<img style='width:90px;' src='" + Server.MapPath("~/Content/Images/cert_form_logo.png") + "'/>");
                    //sb.Append("</td></tr>");
                    //sb.Append("<tr><td style='text-align:center;font-size:20px;'><b>" + UnicodeToKrutidev.GetKrutidev("राजस्थान सरकार") + "  </b></td></tr>");
                    sb.Append("<tr><td style='padding: 10px 5px 10px 5px; text-align: center; height: 30px;'><b><label style='font-size:32px;'>" + UnicodeToKrutidev.GetKrutidev(" कार्यालय रजिस्ट्रार, सहकारी समितियाँ, राजस्थान ") + "</label></b>");
                    sb.Append("</td></tr>");
                    sb.Append("<tr><td style='padding: 8px 35px 0px 15px; text-align: center;  height: 20px;'>");
                    //sb.Append("<b><label style='font-size:22px;'>" + UnicodeToKrutidev.GetKrutidev("बाईस गोदाम सर्किल, नेहरू सहकार भवन, जयपुर") + "</label></b><br/><br/><br/>");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align: left; padding: 10px 15px 10px 15px; text-align: center; height: 20px;'><br/>");
                    sb.Append("<table style='width:100%'>");
                    sb.Append("<tr>");
                    //sb.Append("<td style='text-align:left; " + fontSize + "'> क्रमांक :- <b>  फा. 8(45) सविरा @ ऑडिट @ एम्पैनलमेंट @ 2024-27  </b></td>");/// " + dr["EmpanelledNo"].ToString().Replace("CAI/2021/JAIPUR-","").Replace("CAF/2021/JAIPUR-", "") + "
                    //sb.Append("<td style='text-align:left; " + fontSize + "'> क्रमांक :- <b>" + UnicodeToKrutidev.GetKrutidev(" सविरा/एम्पैनलमेंट/ ") + "</b></td>");
                    sb.Append("<td style='text-align:left; " + fontSize + "'> क्रमांक :- <b>  " + sNoL + "  </b></td>");
                    //sb.Append("<td style='width:20%;text-align:right;" + fontSize + "'> दिनांक :- 07/10/2022 </td>");
                    //sb.Append("<td style='width:20%;text-align:right;" + fontSize + "'> दिनांक :- 28/03/2024 </td>");
                    sb.Append("<td style='width:20%;text-align:right;" + fontSize + "'> दिनांक :- " + DateTime.Now.ToString("dd/MM/yyyy") + " </td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2' style='width:49%;text-align:left;" + fontSize + "'><br/><br/> नाम - " + dr["ApplicantNameEn"].ToString() + " <br/> पता - " + dr["FirmAddress"].ToString() + " <br/> फोन - " + dr["MobileNo"].ToString() + " <br/><br/><br/></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2' style='width:49%;text-align:left;" + fontSize + "'> <p><br/> विषय : सहकारी सोसायटियों की लेखापरीक्षा हेतु एम्पैनलमेंट। </p> </td>");
                    sb.Append("</tr>");


                    sb.Append("</table>");
                    sb.Append("</td>");
                    sb.Append("</tr>");


                    sb.Append("<tr>");
                    //sb.Append("<td style='padding: 15px; line-height: 30px; height: 100px;" + fontSize + "'><p style='text-indent: 60px;'> विषयान्तर्गत सूचित किया जाता है की आपको राजस्थान सहकारी सोसायटी अधिनियम 2001 की धारा 54 के प्रावधानों के तहत सहकारी सोसायटियों की सांविधिक लेखापरीक्षा हेतु गठित पैनल में क्रमांक " + dr["EmpanelledNo"].ToString() + " पर एम्पैनल किया गया है। उक्त एम्पैनलमेंट दिनांक 01.04.2021 से दिनांक 31.03.2024 तक की अवधि के लिये किया गया है। एम्पैनलमेंट आपके द्वारा आवेदन पत्र में उपलब्ध करायी गयी सूचनाओं एवं सलग्न प्रमाण पत्रों के आधार पर किया गया है। सूचनाओं के गलत पाये जाने की स्थिति में आप स्वयं उत्तरदायी होंगे। </p>");
                    //sb.Append("<p> आप सहकारी सोसायटियों की सांविधिक लेखापरीक्षा राजस्थान सहकारी सोसायटी अधिनियम 2001 की धारा 54 व राजस्थान सहकारी सोसायटी नियम 2003 के नियम 72 एवं 73 में वर्णित प्रावधानों के तहत पूर्ण करेंगे व आवेदन के समय स्वीकार किये गये समस्त नियम एवं शर्तो की अनुपालना सुनिश्चित करेंगे।  </p></td>");

                    sb.Append("<td style='padding: 15px; line-height: 30px; height: 100px;" + fontSize + "'><p style='text-indent: 60px;'> उपरोक्त विषयान्तर्गत सूचित किया जाता है की आपको राजस्थान सहकारी सोसायटी अधिनियम 2001 की धारा 54 के प्रावधानों के तहत सहकारी सोसायटियों की सांविधिक लेखापरीक्षा हेतु गठित पैनल में क्रमांक " + dr["EmpanelledNo"].ToString() + " पर पूर्व में अधिसूचित" +
                        " एम्पैनलमेंट दिनांक 01.04.2024 से दिनांक 31.03.2027 तक की शेष अवधि (07.05.2026 से 31.03.2027 तक) के लिये एम्पैनल किया जाता है। एम्पैनलमेंट आपके द्वारा आवेदन पत्र में उपलब्ध करायी गयी सूचनाओं एवं सलग्न प्रमाण पत्रों के आधार पर किया गया है। सूचनाओं के गलत पाये जाने की स्थिति में आप स्वयं उत्तरदायी होंगे। </p>");
                    sb.Append("<p> आप सहकारी सोसायटियों की सांविधिक लेखापरीक्षा राजस्थान सहकारी सोसायटी अधिनियम 2001 की धारा 54 व राजस्थान सहकारी सोसायटी नियम 2003 के नियम 72 एवं 73 में वर्णित प्रावधानों के तहत एवं विभाग द्वारा समय-समय पर जारी होने वाले आदशों/परिपत्रों की पूर्ण पालना करेंगे व आवेदन के समय स्वीकार किये गये समस्त नियम एवं शर्तो की अनुपालना सुनिश्चित करेंगे।  </p>");
                    sb.Append("<p style='text-align: right; font-size: 18px; line-height: 35px; padding-right: 60px;'><b>(शिवदयाल मीना)<br />संयुक्त मुख्य अंकेक्षक (जनरल)&ensp;&ensp;</b></p></td>");

                    sb.Append("</tr>");


                    //sb.Append("<tr><td style='padding: 60px 15px 10px 35px; text-align: right;'><br/><br/><br/><br/><br/><br/><br/></td></tr>");
                    sb.Append("</table>");
                    sb.Append("</div>");


                    System.Text.StringBuilder sb1 = new System.Text.StringBuilder();
                    sb1.Append(UnicodeToKrutidev.FindAndReplaceKrutidev(sb.ToString().Replace("<br>", "<br/>"), true, devFontSize));

                    string fileNameCerti = Guid.NewGuid().ToString().Replace("/", "").Replace("-", "").ToUpper() + ".pdf";
                    string filepath = System.Web.HttpContext.Current.Server.MapPath("~/Content/AuditReport/") + fileNameCerti;


                    if (COMMON_FUNCTION.GeneratePDF(sb1, filepath, ""))
                    {
                        //obj.UpdateAuditEmpanelledCertificate(dr["AuditEmpanelledId"].ToString(), fileNameCerti);
                        esignfiles += (esignfiles != "" ? "#" : "") + filepath;
                        isGeneratePDF = true;
                        dr["CertificateName"] = fileNameCerti;
                    }
                    else
                    {
                        //return "Fail";
                    }
                }
            }

            if (isGeneratePDF)
            {
                var esignResult = COMMON_FUNCTION.EsinghPDF(TXN, esignfiles, "Jaipur", "Joint chief auditor");
                var result = esignResult.data;
                if (esignResult.status == "1")
                {
                    foreach (DataRow dr in DT.Rows) // search whole table
                    {
                        if (AuditorId.Contains(dr["AuditEmpanelledId"].ToString()))
                        {
                            string mobileNo = (Request.Url.Host.Contains("localhost") ? "9460934860" : dr["MobileNo"].ToString()); ;
                            obj.UpdateAuditEmpanelledCertificate(dr["AuditEmpanelledId"].ToString(), dr["CertificateName"].ToString());
                            new EsanchaarController().SendSocietySMS("वर्ष 2024-27 एम्पेनलमेंट के क्रम में सहकारिता विभाग की साइट rajsahakar.rajasthan.gov.in का अवलोकन करें।", mobileNo);
                        }
                    }
                }
            }
        }

        #region Madhuri Payment Verify

        [HttpPost]
        public string GetEmitraTransaction(string SearchText, string ServiceType)
        {
            DataTable Dt = null;
            SocietyModel objSocietyModel = new SocietyModel(new DBLogger());
            CitizenController objCitizenModel = new CitizenController();
            int DistrictId = _LoggedInUser.DistrictId;
            Dt = objSocietyModel.GetEmitraTransaction(SearchText, ServiceType);

            string PayStatus = "";
            for (int i = 0; Dt.Rows.Count > i; i++)
            {
                PayStatus = UpdateAudotorEmpaneledTransaction(Dt.Rows[i]["AuditorIdENC"].ToString(), Dt.Rows[i]["EMitraAppRequestID"].ToString(), "7392", Dt.Rows[i]["SocietyId"].ToString());
                if (PayStatus.ToUpper().Contains("SUCCESS"))
                {
                    i = Dt.Rows.Count;
                }

            }

            return PayStatus;
        }

        [HttpPost]
        public string UpdateAudotorEmpaneledTransaction(string SocietyIdEnc, string EMitraAppRequestID, string SERICEID, string UniqueId = "0")
        {
            DataTable Dt = null;
            string returnval = "";
            VerifyResponse resp = null;
            PGResponse respg = null;
            string encData = "";
            string decryptData = "";
            PGResponse objPGResponse = null;

            string DivHtml = "";

            int i = -1;
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            CitizenModel objCitizenModel = new CitizenModel(new DBLogger());
            SocietyRegistrationEntity objSocietyRegistrationEntity = new SocietyRegistrationEntity();

            if (_LoggedInUser.UserType == "K")
            {
                objSocietyRegistrationEntity.UserType = _LoggedInUser.UserType;
                objSocietyRegistrationEntity.SocietyIDEnc = SocietyIdEnc;
                objSocietyRegistrationEntity.EMitraAppRequestID = EMitraAppRequestID;
                objSocietyRegistrationEntity.ServicesId = int.Parse(SERICEID);
                objSocietyRegistrationEntity.UniqueId = int.Parse(UniqueId);

            }
            else
            {
                objSocietyRegistrationEntity.SSOID = _LoggedInUser.SSOID;
                objSocietyRegistrationEntity.UserType = "C";
                objSocietyRegistrationEntity.SocietyIDEnc = SocietyIdEnc;
                objSocietyRegistrationEntity.ServicesId = int.Parse(SERICEID);
                objSocietyRegistrationEntity.EMitraAppRequestID = EMitraAppRequestID;
            }

            EmitraModelFactory objEmitra = new EmitraModelFactory(new DBLogger());
            string PayStatus = objEmitra.GetPaymentTransaction(objSocietyRegistrationEntity);


            EmitraModelFactory objEmitraModel = new EmitraModelFactory(new FileLogger());

            encData = PayStatus;

            decryptData = encData;

            DivHtml = objCitizenModel.UpdateOnlinePaymentStatus("", SocietyIdEnc, EMitraAppRequestID, "NO", decryptData, "1");

            objPGResponse = JsonConvert.DeserializeObject<PGResponse>(DivHtml);
            if (objPGResponse.STATUS.ToString().Contains("SUCCESS"))
            {
                AuditorModel objEM = new AuditorModel(new FileLogger());
                objEM.SetAuditEmpanelledFinalSubmit(EMitraAppRequestID);
            }
            else
            {
            }
            //}
            return PayStatus;
        }

        #endregion



        #region Madhhuri chk If Society Previously Audit By CA or Department

        public string chkIfSocietyPreviouslyAuditByCAorDepartment(string SocietyIdEnc)
        {

            AuditorModel auditorModel = new AuditorModel();
            string a = auditorModel.chkIfSocietyPreviouslyAuditByCAorDepartment(SocietyIdEnc);
            return a;
        }
        #endregion



        #region Added New Filter FinYear on 13-04-2026
        [HttpGet]
        public JsonResult GetSectorDetailsByIsCredit(string actionName = "")
        {
            var responce = new APIResponce();
            AuditorModel _auditorModel = new AuditorModel(new FileLogger());
            var ds = _auditorModel.GetFinYearFilterData(actionName);
            if (ds != null)
            {
                responce.Data = new
                {
                    FinYearData = ds.Tables.Count > 0 ? COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]) : null,
                };
                responce.Status = "200";
                responce.Message = "Success";
            }
            else
            {
                responce.Status = "500";
                responce.Message = "Internal Server Error.";
            }
            return Json(new { Result = responce }, JsonRequestBehavior.AllowGet);
        }

        #endregion



        public ActionResult AuditorPurchaseSale()
        {
            return View();
        }

        [HttpGet]
        [ActionName("GetUserDetailsAuditBySSO")]
        public string GetUserDetailsAuditBySSO()
        {
            DataTable dt = new AuditorModel().GetUserDetailsAuditBySSO();

            return COMMON_FUNCTION.DataTableToJSONString(dt);
        }

        public ActionResult AuditorCurrentYearForm()
        {
            UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
            //ViewBag.DistrictName = _LoggedInUser.DisplayNameEn;
            //DateTime today = DateTime.Today;
            //string financialYear = today.Month >= 4 ? $"{today.Year}-{(today.Year + 1) % 100:D2}" : $"{today.Year - 1}-{today.Year % 100:D2}";
            //ViewBag.FinacialYear = financialYear;
            return View();
        }



        [HttpGet]
        public JsonResult GetCurrentYearMPR(
            int districtId = 0,
            string financialYear = "",
            byte month = 0)
        {
            try
            {
                UserEntity _LoggedInUser =
                    (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

                if (_LoggedInUser == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "User session expired."
                    }, JsonRequestBehavior.AllowGet);
                }

                districtId = _LoggedInUser.DistrictId;

                if (districtId <= 0 || string.IsNullOrWhiteSpace(financialYear))
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Invalid MPR request."
                    }, JsonRequestBehavior.AllowGet);
                }

                DataTable dt = new AuditorModel().GetCurrentYearMPR(
                    districtId,
                    financialYear,
                    month,
                    _LoggedInUser.UserId,
                    _LoggedInUser.RoleId
                );

                var records = new List<object>();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        records.Add(new
                        {
                            CommitteeTypeId = row["CommitteeTypeId"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["CommitteeTypeId"]),

                            CommitteeTypeName_En = Convert.ToString(row["CommitteeTypeName_En"]),
                            CommitteeTypeName_Hin = Convert.ToString(row["CommitteeTypeName_Hin"]),

                            TotalCommitteesCurrentYear = row["TotalCommitteesCurrentYear"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["TotalCommitteesCurrentYear"]),

                            ProposalDepartment = row["ProposalDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["ProposalDepartment"]),

                            ProposalCA = row["ProposalCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["ProposalCA"]),

                            ProposalAllocationRemaining = row["ProposalRemaining"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["ProposalRemaining"]),

                            AllocationDepartment = row["AllocationDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AllocationDepartment"]),

                            AllocationCA = row["AllocationCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AllocationCA"]),

                            CurrentAuditedProposalDepartment = row["AuditedProposalDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AuditedProposalDepartment"]),

                            CurrentAuditedProposalCA = row["AuditedProposalCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AuditedProposalCA"]),

                            CurrentAuditedAllocationDepartment = row["AuditedAllocationDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AuditedAllocationDepartment"]),

                            CurrentAuditedAllocationCA = row["AuditedAllocationCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["AuditedAllocationCA"]),

                            PreviousAuditedProposalDepartment = row["PreviousAuditedProposalDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["PreviousAuditedProposalDepartment"]),

                            PreviousAuditedProposalCA = row["PreviousAuditedProposalCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["PreviousAuditedProposalCA"]),

                            PreviousAuditedAllocationDepartment = row["PreviousAuditedAllocationDepartment"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["PreviousAuditedAllocationDepartment"]),

                            PreviousAuditedAllocationCA = row["PreviousAuditedAllocationCA"] == DBNull.Value
                                ? 0 : Convert.ToInt32(row["PreviousAuditedAllocationCA"])
                        });
                    }
                }

                return Json(new
                {
                    Success = true,
                    Records = records
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Use your existing application logger here.
                System.Diagnostics.Trace.TraceError(
                    "GetCurrentYearMPR failed: " + ex);

                Response.StatusCode = 500;

                return Json(new
                {
                    Success = false,
                    Message = "Unable to retrieve MPR records."
                }, JsonRequestBehavior.AllowGet);
            }
        }


        //[HttpGet]
        //public JsonResult GetCurrentYearMPR(int districtId = 0, string financialYear = "", byte month = 0)
        //{
        //    var records = new List<object>();
        //    UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        //    districtId = _LoggedInUser.DistrictId;
        //    //DateTime today = DateTime.Today;
        //    //financialYear = today.Month >= 4 ? $"{today.Year}-{(today.Year + 1) % 100:D2}" : $"{today.Year - 1}-{today.Year % 100:D2}";
        //    //month = (byte)DateTime.Today.Month;
        //    //ViewBag.DistrictName = _LoggedInUser.DisplayNameEn;
        //    //ViewBag.FinacialYear = financialYear;
        //    try
        //    {
        //        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["RajeevikaConStr"].ConnectionString;

        //        using (SqlConnection con = new SqlConnection(connectionString))
        //        using (SqlCommand cmd = new SqlCommand("dbo.USP_Get_AuditMprCommitteeCurrentYear", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@DistrictId", SqlDbType.Int).Value = districtId;
        //            cmd.Parameters.Add("@FinancialYear", SqlDbType.VarChar, 9).Value = financialYear;
        //            cmd.Parameters.Add("@Month", SqlDbType.TinyInt).Value = month;
        //            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = _LoggedInUser.UserId;
        //            cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = _LoggedInUser.RoleId;
        //            con.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    records.Add(new
        //                    {
        //                        CommitteeTypeId = Convert.ToInt32(reader["CommitteeTypeId"]),
        //                        CommitteeTypeName_En = Convert.ToString(reader["CommitteeTypeName_En"]),
        //                        CommitteeTypeName_Hin = Convert.ToString(reader["CommitteeTypeName_Hin"]),
        //                        TotalCommitteesCurrentYear = Convert.ToInt32(reader["TotalCommitteesCurrentYear"]),
        //                        ProposalDepartment = Convert.ToInt32(reader["ProposalDepartment"]),
        //                        ProposalCA = Convert.ToInt32(reader["ProposalCA"]),
        //                        ProposalAllocationRemaining = Convert.ToInt32(reader["ProposalRemaining"]),
        //                        AllocationDepartment = Convert.ToInt32(reader["AllocationDepartment"]),
        //                        AllocationCA = Convert.ToInt32(reader["AllocationCA"]),
        //                        CurrentAuditedProposalDepartment = Convert.ToInt32(reader["AuditedProposalDepartment"]),
        //                        CurrentAuditedProposalCA = Convert.ToInt32(reader["AuditedProposalCA"]),
        //                        CurrentAuditedAllocationDepartment = Convert.ToInt32(reader["AuditedAllocationDepartment"]),
        //                        CurrentAuditedAllocationCA = Convert.ToInt32(reader["AuditedAllocationCA"]),
        //                        // Previous month's audited values
        //                        PreviousAuditedProposalDepartment = Convert.ToInt32(reader["PreviousAuditedProposalDepartment"]),
        //                        PreviousAuditedProposalCA = Convert.ToInt32(reader["PreviousAuditedProposalCA"]),
        //                        PreviousAuditedAllocationDepartment = Convert.ToInt32(reader["PreviousAuditedAllocationDepartment"]),
        //                        PreviousAuditedAllocationCA = Convert.ToInt32(reader["PreviousAuditedAllocationCA"])
        //                    });
        //                }
        //            }
        //        }
        //        return Json(new { Success = true, Records = records }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception using your existing logging framework.
        //        System.Diagnostics.Trace.TraceError("GetCurrentYearMPR failed: " + ex);
        //        Response.StatusCode = 500;
        //        return Json(new { Success = false, Message = "Unable to retrieve MPR records." }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        public ActionResult AuditorEquityLiabilities()
        {
            return View();
        }

        public ActionResult AuditorSaleLiabilities()
        {
            return View();
        }

        //public ActionResult AuditorAuditFees()
        //{
        //    return View();
        //}

        public ActionResult AuditorliabilityAndIncome()
        {
            if (Convert.ToInt32(Session["KVSSId"] ?? 0) == 0 && string.IsNullOrEmpty(Convert.ToString(Session["FinancialYear"])))
            {
                TempData["Message"] = "Please select KVSS and Financial Year first.";
            }

            return View();

            //Session["FinancialYear"].ToString();
            //Session["KVSSId"].ToString();
            //return View();
        }

        public ActionResult AuditorAssestAndExpences()
        {
            if (Convert.ToInt32(Session["KVSSId"] ?? 0) == 0 && string.IsNullOrEmpty(Convert.ToString(Session["FinancialYear"])))
            {
                TempData["Message"] = "Please select KVSS and Financial Year first.";
            }

            return View();

            //Session["FinancialYear"].ToString();
            //Session["KVSSId"].ToString();
            //return View();
        }

        public ActionResult AuditorBankReconciliotion(int? HeaderId)
        {
            if (Convert.ToInt32(Session["KVSSId"] ?? 0) == 0 && string.IsNullOrEmpty(Convert.ToString(Session["FinancialYear"])))
            {
                TempData["Message"] = "Please select KVSS and Financial Year first.";
            }
            return View();
        }


        public ActionResult AuditorBankReconciliotionDetail()
        {
            Session["KVSSId"] = 128090;
            Session["FinancialYear"] = "2025-26";
            if (Convert.ToInt32(Session["KVSSId"] ?? 0) == 0 && string.IsNullOrEmpty(Convert.ToString(Session["FinancialYear"])))
            {
                TempData["Message"] = "Please select KVSS and Financial Year first.";
            }

            return View();



            //Session["FinancialYear"].ToString();
            //Session["KVSSId"].ToString();
            //return View();
        }




        public ActionResult AuditorDepreciationSchedule()
        {
            return View();
        }
        public ActionResult AuditorDetailedAssetClassification()
        {
            return View();
        }
        public ActionResult Auditorotherprovision()
        {
            return View();
        }
        public ActionResult AuditorBudget()
        {
            return View();
        }
        public ActionResult AuditorotherAnx()
        {
            return View();
        }
        public ActionResult AuditorTradeAccount()
        {
            return View();
        }
        public ActionResult AuditorProfitAndLossAc()
        {
            return View();
        }
        public ActionResult AuditorAppropriation()
        {
            return View();
        }
        public ActionResult AuditorBalanceSheet()
        {
            return View();
        }


        //[HttpPost]
        //public JsonResult SaveCurrentYearMPR(AuditMprCurrentYearRequest request)
        //{
        //    try
        //    {
        //        DateTime today = DateTime.Today;
        //        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        //        //request.DistrictId = _LoggedInUser.DistrictId;
        //        //request.Month = (byte)DateTime.Today.Month;
        //        //request.FinancialYear = today.Month >= 4 ? $"{today.Year}-{(today.Year + 1) % 100:D2}" : $"{today.Year - 1}-{today.Year % 100:D2}";
        //        request.Office = 1;
        //        request.UserRoleMappingId = _LoggedInUser.UserRoleDeptMappingId;
        //        request.RoleId = _LoggedInUser.RoleId;
        //        request.UpdatedBy = _LoggedInUser.UserId;
        //        if (request == null || request.DistrictId <= 0 || string.IsNullOrWhiteSpace(request.FinancialYear) || request.Month < 1 || request.Month > 12 || request.Records == null || request.Records.Count == 0)
        //        {
        //            return Json(new
        //            {
        //                Success = false,
        //                Message = "Invalid MPR form data."
        //            });
        //        }
        //        // TODO: 
        //        DataTable table = new DataTable();
        //        table.Columns.Add("CommitteeTypeId", typeof(int));
        //        table.Columns.Add("TotalCommitteesCurrentYear", typeof(int));
        //        table.Columns.Add("ProposalDepartment", typeof(int));
        //        table.Columns.Add("ProposalCA", typeof(int));
        //        table.Columns.Add("AllocationDepartment", typeof(int));
        //        table.Columns.Add("AllocationCA", typeof(int));
        //        table.Columns.Add("ProposalAllocationRemaining", typeof(int));

        //        table.Columns.Add("CurrentAuditedProposalDepartment", typeof(int));
        //        table.Columns.Add("CurrentAuditedProposalCA", typeof(int));
        //        table.Columns.Add("CurrentAuditedAllocationDepartment", typeof(int));
        //        table.Columns.Add("CurrentAuditedAllocationCA", typeof(int));

        //        table.Columns.Add("PreviousAuditedProposalDepartment", typeof(int));
        //        table.Columns.Add("PreviousAuditedProposalCA", typeof(int));
        //        table.Columns.Add("PreviousAuditedAllocationDepartment", typeof(int));
        //        table.Columns.Add("PreviousAuditedAllocationCA", typeof(int));

        //        foreach (var item in request.Records)
        //        {
        //            table.Rows.Add(
        //                item.CommitteeTypeId,
        //                item.TotalCommitteesCurrentYear,
        //                item.ProposalDepartment,
        //                item.ProposalCA,
        //                item.AllocationDepartment,
        //                item.AllocationCA,
        //                item.ProposalAllocationRemaining,
        //                item.CurrentAuditedProposalDepartment,
        //                item.CurrentAuditedProposalCA,
        //                item.CurrentAuditedAllocationDepartment,
        //                item.CurrentAuditedAllocationCA,
        //                item.PreviousAuditedProposalDepartment,
        //                item.PreviousAuditedProposalCA,
        //                item.PreviousAuditedAllocationDepartment,
        //                item.PreviousAuditedAllocationCA
        //            );
        //        }

        //        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["RajeevikaConStr"].ConnectionString;

        //        using (SqlConnection con = new SqlConnection(connectionString))
        //        using (SqlCommand cmd = new SqlCommand("dbo.USP_Save_AuditMprCommitteeCurrentYear", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@DistrictId", SqlDbType.Int).Value = request.DistrictId;
        //            cmd.Parameters.Add("@FinancialYear", SqlDbType.VarChar, 9).Value = request.FinancialYear;
        //            cmd.Parameters.Add("@Month", SqlDbType.TinyInt).Value = request.Month;
        //            cmd.Parameters.Add("@Office", SqlDbType.Int).Value = request.Office;
        //            cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = request.RoleId;
        //            cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = request.UpdatedBy;
        //            cmd.Parameters.Add("@UserRoleMappingId", SqlDbType.Int).Value = request.UserRoleMappingId;
        //            SqlParameter tvp = cmd.Parameters.Add("@Records", SqlDbType.Structured);
        //            tvp.TypeName = "dbo.AuditMprCurrentYearTableType";
        //            tvp.Value = table;
        //            con.Open();
        //            // Open connection before executing if it is not already open.
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    bool success = Convert.ToBoolean(reader["Success"]);
        //                    string message = Convert.ToString(reader["Message"]);
        //                    // Return success and message from your data access method.
        //                }
        //            }
        //        }
        //        return Json(new
        //        {
        //            Success = true,
        //            Message = "MPR form received successfully."
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception using your application's logger.
        //        return Json(new
        //        {
        //            Success = false,
        //            Message = "An error occurred while saving the MPR form."
        //        });
        //    }
        //}




        [HttpPost]
        public JsonResult SaveCurrentYearMPR(AuditMprCurrentYearRequest request)
        {
            try
            {
                UserEntity _LoggedInUser =
                    (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

                if (_LoggedInUser == null || request == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Invalid MPR form data."
                    });
                }

                request.Office = 1;
                request.UserRoleMappingId = _LoggedInUser.UserRoleDeptMappingId;
                request.RoleId = _LoggedInUser.RoleId;
                request.UpdatedBy = _LoggedInUser.UserId;
                request.DistrictId = _LoggedInUser.DistrictId;

                if (request.DistrictId <= 0 ||
                    string.IsNullOrWhiteSpace(request.FinancialYear) ||
                    request.Month < 1 ||
                    request.Month > 12 ||
                    request.Records == null ||
                    request.Records.Count == 0)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Invalid MPR form data."
                    });
                }

                int result = new AuditorModel().SaveCurrentYearMPR(request);

                return Json(new
                {
                    Success = result > 0,
                    Message = result > 0
                        ? "MPR form saved successfully."
                        : "Unable to save MPR form."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Success = false,
                    Message = ex.InnerException.ToString() // "An error occurred while saving MPR form."
                });
            }
        }


        public ActionResult AuditorAuditFees()
        {
            return View();
        }

        [HttpGet]
        [ActionName("GetAuditFeesDetails")]
        public string GetAuditFeesDetails(int month, string financialYear, int districtId)
        {
            //DataTable dt = new AuditorModel().GetAuditFeesDetails(month, financialYear, districtId);
            //return COMMON_FUNCTION.DataTableToJSONString(dt);
            AuditorModel auditorModel = new AuditorModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetAuditFeesDetails(month, financialYear, districtId));
        }

        [HttpPost]
        public int SaveAuditFees(List<AuditMprFeesModel> model)
        {
            int result = new AuditorModel().SaveAuditResult(model);
            return result;
        }

        public JsonResult GetAuditAccountHeaderMaster(int? tabId, int? kvssId, string financialYear)
        {
            try
            {

                // If Session is null, assign the selected KVSS ID
                if (Session["KVSSId"] == null && kvssId > 0)
                {
                    Session["KVSSId"] = kvssId;
                }
                else
                {
                    // Otherwise, use the existing Session value
                    kvssId = Convert.ToInt32(Session["KVSSId"]);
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

                DataSet ds = new AuditorModel()
                    .GetAuditAccountHeaderMasterData(
                        tabId,
                        kvssId,
                        financialYear
                    );

                var result = new
                {
                    TabList = ds.Tables.Count > 0
                        ? csCommon.ConvertDataTableToDynamic(ds.Tables[0])
                        : new List<Dictionary<string, object>>(),

                    HeaderList = ds.Tables.Count > 1
                        ? csCommon.ConvertDataTableToDynamic(ds.Tables[1])
                        : new List<Dictionary<string, object>>()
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



        [HttpPost]
        public JsonResult SaveAuditAccountOpeningBalance(AuditAccountOpeningBalanceRequest request)
        {
            try
            {
                // 1. Validate request
                if (request == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.FinancialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Financial year is required."
                    });
                }

                if (request.KVSSId <= 0 || request.TabId <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid society or tab selection."
                    });
                }

                // 2. Initialize lists if null
                request.Details = request.Details
                    ?? new List<AuditAccountOpeningBalanceItem>();

                request.CustomHeaderDetails = request.CustomHeaderDetails
                    ?? new List<AuditAccountCustomHeaderItem>();

                // 3. Check whether any data is available
                if (request.Details.Count == 0 &&
                    request.CustomHeaderDetails.Count == 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "No entries found to save."
                    });
                }

                // 4. Validate custom heading data
                foreach (var item in request.CustomHeaderDetails)
                {
                    if (item.ParentHeaderId <= 0)
                    {
                        return Json(new
                        {
                            Status = 0,
                            Message = "Invalid parent heading."
                        });
                    }

                    if (string.IsNullOrWhiteSpace(item.HeaderNameEnglish))
                    {
                        return Json(new
                        {
                            Status = 0,
                            Message = "Please enter custom heading name."
                        });
                    }
                }

                // 5. Get logged-in user
                UserEntity loggedInUser =
                    (UserEntity)Session[SessionIdentity.Admin];

                if (loggedInUser == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Session expired. Please login again."
                    });
                }

                long userId = loggedInUser.UserId;

                // 6. Prepare normal opening balance TVP
                DataTable dtDetails = new DataTable();

                dtDetails.Columns.Add("HeaderId", typeof(int));
                dtDetails.Columns.Add("OpeningBalance", typeof(decimal));

                foreach (var item in request.Details)
                {
                    dtDetails.Rows.Add(
                        item.HeaderId,
                        item.OpeningBalance
                    );
                }

                // 7. Prepare custom heading TVP
                DataTable dtCustomHeaderDetails = new DataTable();

                dtCustomHeaderDetails.Columns.Add("HeaderId", typeof(int));
                dtCustomHeaderDetails.Columns.Add("ParentHeaderId", typeof(int));
                dtCustomHeaderDetails.Columns.Add("SocietyTypeId", typeof(int));
                dtCustomHeaderDetails.Columns.Add("HeaderNameEnglish", typeof(string));
                dtCustomHeaderDetails.Columns.Add("HeaderNameHindi", typeof(string));
                dtCustomHeaderDetails.Columns.Add("OpeningBalance", typeof(decimal));

                foreach (var item in request.CustomHeaderDetails)
                {
                    dtCustomHeaderDetails.Rows.Add(
                        item.HeaderId,
                        item.ParentHeaderId,
                        item.SocietyTypeId,
                        item.HeaderNameEnglish ?? "",
                        item.HeaderNameHindi ?? "",
                        item.OpeningBalance
                    );
                }

                // 8. Call combined stored procedure
                DataTable result = new AuditorModel()
                    .SaveAuditAccountOpeningBalance(
                        request.KVSSId,
                        request.TabId,
                        request.FinancialYear,
                        userId,
                        dtDetails,
                        dtCustomHeaderDetails
                    );

                // 9. Return response
                if (result != null && result.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(result.Rows[0]["Status"]),
                        Message = Convert.ToString(result.Rows[0]["Message"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save opening balance."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save opening balance. " + ex.Message
                });
            }
        }


        //[HttpPost]
        //public JsonResult SaveAuditAccountOpeningBalance(AuditAccountOpeningBalanceRequest request)
        //{
        //    try
        //    {
        //        if (request == null ||
        //            request.Details == null ||
        //            request.Details.Count == 0)
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "No opening balance entries found."
        //            });
        //        }

        //        // testing 


        //        if (request == null)
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "Invalid request."
        //            });
        //        }

        //        if (request.Details == null || request.Details.Count == 0)
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "No opening balance entries found."
        //            });
        //        }

        //        if (string.IsNullOrWhiteSpace(request.FinancialYear))
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "Financial year is required."
        //            });
        //        }

        //        if (request.KVSSId <= 0 || request.TabId <= 0)
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "Invalid society or tab selection."
        //            });
        //        }

        //        // end testing 



        //        // Get logged-in user from session
        //        UserEntity loggedInUser =
        //            (UserEntity)Session[SessionIdentity.Admin];

        //        if (loggedInUser == null)
        //        {
        //            return Json(new
        //            {
        //                Status = 0,
        //                Message = "Session expired. Please login again."
        //            });
        //        }

        //        DataTable dtDetails = new DataTable();

        //        dtDetails.Columns.Add("HeaderId", typeof(int));
        //        dtDetails.Columns.Add("OpeningBalance", typeof(decimal));

        //        foreach (var item in request.Details)
        //        {
        //            dtDetails.Rows.Add(
        //                item.HeaderId,
        //                item.OpeningBalance
        //            );
        //        }


        //        DateTime today = DateTime.Today;
        //        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];


        //        // Replace UserId below with your actual logged-in user ID property
        //        // if it has a different name in UserEntity.
        //        long userId = _LoggedInUser.UserId;




        //        DataTable result = new AuditorModel()
        //                .SaveAuditAccountOpeningBalance(
        //                    request.KVSSId,
        //                    request.TabId,
        //                    request.FinancialYear,
        //                    userId,
        //                    dtDetails
        //                );

        //        if (result != null && result.Rows.Count > 0)
        //        {
        //            return Json(new
        //            {
        //                Status = Convert.ToInt32(result.Rows[0]["Status"]),
        //                Message = Convert.ToString(result.Rows[0]["Message"])
        //            });
        //        }

        //        return Json(new
        //        {
        //            Status = 0,
        //            Message = "Unable to save opening balance."
        //        });
        //    }
        //    catch (Exception ex)
        //    {

        //        return Json(new
        //        {
        //            Status = 0,
        //            Message = "administrator." + ex.Message.ToString()
        //        });
        //    }
        //}



        [HttpPost]
        public JsonResult SaveAuditAccountCustomHeader(AuditAccountCustomHeaderRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new { Status = 0, HeaderId = 0, Message = "Invalid request." });
                }

                if (string.IsNullOrWhiteSpace(request.HeaderNameEnglish))
                {
                    return Json(new { Status = 0, HeaderId = 0, Message = "Please enter subheading name." });
                }

                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
                // Replace UserId with the actual user ID property in your UserEntity, if different.


                if (_LoggedInUser == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        HeaderId = 0,
                        Message = "Session expired. Please login again."
                    });
                }

                long userId = _LoggedInUser.UserId;

                DataTable dt = new AuditorModel()
                    .SaveAuditAccountCustomHeader(request, userId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(dt.Rows[0]["Status"]),
                        HeaderId = Convert.ToInt32(dt.Rows[0]["HeaderId"]),
                        Message = Convert.ToString(dt.Rows[0]["Message"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    HeaderId = 0,
                    Message = "Unable to save subheading."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    HeaderId = 0,
                    Message = ex.Message
                });
            }
        }


        [HttpPost]
        public JsonResult DeleteAuditAccountCustomHeader(AuditAccountCustomHeaderDeleteRequest request)
        {
            try
            {
                if (request == null || request.HeaderId <= 0 || request.KVSSSocietyId <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                UserEntity _LoggedInUser =
                    (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

                if (_LoggedInUser == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Session expired. Please login again."
                    });
                }

                long userId = _LoggedInUser.UserId;

                DataTable dt = new AuditorModel()
                    .DeleteAuditAccountCustomHeader(
                        request.HeaderId,
                        request.KVSSSocietyId,
                        userId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(dt.Rows[0]["Status"]),
                        Message = Convert.ToString(dt.Rows[0]["Message"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to delete heading."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }



        //public int SaveAuditMprCommitteeCurrentYear( AuditMprCommitteeCurrentYear entity)
        //{
        //    try
        //    {
        //        // Set the logged-in user ID
        //        // entity.CreatedBy = _LoggedInUser.UserId;

        //        // Call the database/business model method 
        //        AuditorModel obj = new AuditorModel(); 


        //        return obj.AuditMprCommitteeCurrentYearInsert(entity);
        //    }
        //    catch (Exception ex)
        //    {

        //        return 0;
        //        // Log the exception as per your existing logging mechanism
        //        // throw;
        //    }
        //}

        [HttpGet]
        [ActionName("GetAllAuditorSalePurchaseList")]
        public string GetAllAuditorSalePurchaseList(int? KVSSId, string financialYear)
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

            AuditorModel auditorModel = new AuditorModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetAllAuditorSalePurchaseList(KVSSId, financialYear));
        }

        [HttpPost]
        public int SaveAuditorSalePurchase(AuditSPRequest request)
        {
            if (Session["FinancialYear"] != null)
            {
                request.FinancialYear = Convert.ToString(Session["FinancialYear"]);
            }
            if (Session["KVSSId"] != null && Convert.ToInt32(Session["KVSSId"]) > 0)
            {
                request.KVSSId = Convert.ToInt32(Session["KVSSId"]);
            }

            int result = new AuditorModel().SaveAuditorSalePurchase(request);
            return result;
        }



        public JsonResult GetAuditAssetClassificationDetails(
            int? kvssId,
            string financialYear,
            int? tabId)
        {
            try
            {
                tabId = 1;
                // KVSS Session
                if (Session["KVSSId"] == null && kvssId > 0)
                {
                    Session["KVSSId"] = kvssId;
                }
                else if (Session["KVSSId"] != null)
                {
                    kvssId = Convert.ToInt32(Session["KVSSId"]);
                }

                // Financial Year Session
                if (Session["FinancialYear"] == null &&
                    !string.IsNullOrEmpty(financialYear))
                {
                    Session["FinancialYear"] = financialYear;
                }
                else if (Session["FinancialYear"] != null)
                {
                    financialYear = Convert.ToString(Session["FinancialYear"]);
                }


                string auditKVSSName = "";
                // If Session is null, assign the selected KVSS ID
                if (Session["KVSSId"] == null && kvssId > 0)
                {
                    Session["KVSSId"] = kvssId;
                }
                else
                {
                    // Otherwise, use the existing Session value
                    kvssId = Convert.ToInt32(Session["KVSSId"]);
                    SocietyModel objMenuActionModel = new SocietyModel(new FileLogger());
                    DataTable DT = null;
                    DT = objMenuActionModel.ServiceGetSocietyNameById(kvssId);
                    if (DT != null && DT.Rows.Count > 0)
                    {
                        auditKVSSName = Convert.ToString(DT.Rows[0]["SocietyName"]);
                    }
                    Session["AuditKVSSName"] = auditKVSSName;
                }


                // Pass values to View
                ViewBag.KVSSId = Convert.ToInt32(Session["KVSSId"]);
                ViewBag.FinancialYear = Session["FinancialYear"];

                // Validate
                if (!kvssId.HasValue || kvssId.Value <= 0 ||
                    string.IsNullOrEmpty(financialYear))
                {
                    return Json(new
                    {
                        TabList = new List<Dictionary<string, object>>(),
                        HeaderList = new List<Dictionary<string, object>>()
                    }, JsonRequestBehavior.AllowGet);
                }

                // Get Data
                DataSet ds = new AuditorModel()
                    .GetAuditAccountHeaderMasterAssestClassificationData(
                        tabId,
                        kvssId.Value,
                        financialYear
                    );

                // Two Result Sets
                var result = new
                {
                    TabList = ds != null && ds.Tables.Count > 0
                        ? csCommon.ConvertDataTableToDynamic(ds.Tables[0])
                        : new List<Dictionary<string, object>>(),

                    HeaderList = ds != null && ds.Tables.Count > 1
                        ? csCommon.ConvertDataTableToDynamic(ds.Tables[1])
                        : new List<Dictionary<string, object>>()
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



        [HttpPost]
        public JsonResult SaveAuditAssetClassificationDetails(
            AuditAssetClassificationSaveRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (request.KVSSId <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Please select KVSS society."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.FinancialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Financial Year is required."
                    });
                }

                if (request.Details == null || request.Details.Count == 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "No asset classification details found."
                    });
                }

                UserEntity _LoggedInUser =
                    (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];

                if (_LoggedInUser == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Session expired. Please login again."
                    });
                }

                long userId = _LoggedInUser.UserId;

                // Validate detail records
                foreach (var item in request.Details)
                {
                    if (item.HeaderId <= 0)
                    {
                        return Json(new
                        {
                            Status = 0,
                            Message = "Invalid asset header found."
                        });
                    }

                    if (item.Principal < 0 ||
                        item.Interest < 0 ||
                        item.TotalOverdue < 0 ||
                        item.StandardAmount < 0 ||
                        item.SubStandardAmount < 0 ||
                        item.DoubtfulIAmount < 0 ||
                        item.DoubtfulIIAmount < 0 ||
                        item.DoubtfulIIIAmount < 0 ||
                        item.LossAssetAmount < 0)
                    {
                        return Json(new
                        {
                            Status = 0,
                            Message = "Negative amounts are not allowed."
                        });
                    }
                }

                DataTable dt = new AuditorModel()
                    .SaveAuditAssetClassificationDetails(request, userId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(dt.Rows[0]["Status"]),
                        Message = Convert.ToString(dt.Rows[0]["Message"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save asset classification details."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    Message = ex.Message
                });
            }
        }

        public JsonResult GetAuditAssetClassificationSummary(
    int? kvssId,
    string financialYear,
    int? tabId)
        {
            try
            {
                if (Session["KVSSId"] == null && kvssId.HasValue && kvssId.Value > 0)
                {
                    Session["KVSSId"] = kvssId.Value;
                }

                if (!kvssId.HasValue || kvssId.Value <= 0)
                {
                    kvssId = Session["KVSSId"] != null
                        ? Convert.ToInt32(Session["KVSSId"])
                        : (int?)null;
                }

                if (!kvssId.HasValue || kvssId.Value <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Please select KVSS society."
                    }, JsonRequestBehavior.AllowGet);
                }

                if (string.IsNullOrWhiteSpace(financialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Financial Year is required."
                    }, JsonRequestBehavior.AllowGet);
                }

                DataSet ds = new AuditorModel()
    .GetAuditAssetClassificationSummary(
        kvssId.Value,
        financialYear,1);

                var summaryList = new List<object>();

                decimal totalOverdue = 0;
                decimal odProvisionRequired = 0;
                decimal odRate = 100;

                // Result Set 1: Asset Classification Summary
                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtSummary = ds.Tables[0];

                    foreach (DataRow row in dtSummary.Rows)
                    {
                        summaryList.Add(new
                        {
                            SortOrder = Convert.ToInt32(row["SortOrder"]),
                            Category = Convert.ToString(row["Category"]),
                            AccountCount = Convert.ToInt32(row["AccountCount"]),
                            Outstanding = Convert.ToDecimal(row["Outstanding"]),
                            Rate = Convert.ToDecimal(row["Rate"]),
                            ProvisionRequired = Convert.ToDecimal(row["ProvisionRequired"]),

                            // Not available from current procedure
                            OldProvision = 0m,
                            RequiredProvision = Convert.ToDecimal(row["ProvisionRequired"])
                        });
                    }
                }

                // Result Set 2: OD Interest Provision
                if (ds != null && ds.Tables.Count > 1 &&
                    ds.Tables[1].Rows.Count > 0)
                {
                    DataRow odRow = ds.Tables[1].Rows[0];

                    totalOverdue = Convert.ToDecimal(odRow["TotalOverdue"]);
                    odRate = Convert.ToDecimal(odRow["Rate"]);
                    odProvisionRequired = Convert.ToDecimal(odRow["ProvisionRequired"]);
                }

                return Json(new
                {
                    Status = 1,
                    Message = "Summary fetched successfully.",

                    SummaryList = summaryList,

                    TotalOverdue = totalOverdue,
                    ODRate = odRate,
                    ODProvisionRequired = odProvisionRequired
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {


                return Json(new
                {
                    Status = 0,
                    Message = "Unable to fetch asset classification summary."
                }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        public JsonResult SaveAuditAssetClassificationSummary(
    AuditAssetClassificationSummarySaveRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (request.Details == null || request.Details.Count == 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "No Classification Summary data found."
                    });
                }

                if (request.KVSSId <= 0 || string.IsNullOrEmpty(request.FinancialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "KVSS and Financial Year are required."
                    });
                }

                // Get logged-in user ID
                long userId = Convert.ToInt64(Session["UserId"]);

                AuditorModel objModel = new AuditorModel();

                DataTable dt = objModel.SaveAuditAssetClassificationSummary(
                    request,
                    userId
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = 1,
                        Message = request.IsDraft
                            ? "Classification Summary Draft saved successfully."
                            : "Classification Summary saved successfully."
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save Classification Summary."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    Message = "Error while saving Classification Summary."
                });
            }
        }

        // Other provision

        public JsonResult GetAuditOtherProvision(
            int? kvssId,
            string financialYear)
        {
            try
            {
                // =====================================
                // 1. Get KVSSId from Session
                // =====================================
                if (Session["KVSSId"] == null &&
                    kvssId.HasValue && kvssId.Value > 0)
                {
                    Session["KVSSId"] = kvssId.Value;
                }

                if (!kvssId.HasValue || kvssId.Value <= 0)
                {
                    kvssId = Session["KVSSId"] != null
                        ? Convert.ToInt32(Session["KVSSId"])
                        : (int?)null;
                }

                if (!kvssId.HasValue || kvssId.Value <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Please select KVSS society."
                    }, JsonRequestBehavior.AllowGet);
                }

                // =====================================
                // 2. Validate Financial Year
                // =====================================
                if (string.IsNullOrWhiteSpace(financialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Financial Year is required."
                    }, JsonRequestBehavior.AllowGet);
                }

                // =====================================
                // 3. Get Other Provision Records
                // =====================================
                DataSet ds = new AuditorModel()
                    .GetAuditOtherProvision(
                        kvssId.Value,
                        financialYear);

                var provisionList = new List<object>();

                // =====================================
                // 4. Result Set: Other Provision Details
                // =====================================
                if (ds != null &&
                    ds.Tables.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    foreach (DataRow row in dt.Rows)
                    {
                        provisionList.Add(new
                        {
                            HeaderId = Convert.ToInt32(row["HeaderId"]),

                            ParentHeaderId = row["ParentHeaderId"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(row["ParentHeaderId"]),

                            HeaderCode = Convert.ToString(row["HeaderCode"]),

                            HeaderNameHindi = Convert.ToString(row["HeaderNameHindi"]),

                            HeaderNameEnglish = Convert.ToString(row["HeaderNameEnglish"]),

                            OtherProvisionId = Convert.ToInt64(row["Id"]),

                            Provision = Convert.ToDecimal(row["Provision"]),

                            ProvisionForAuditFees =
                                Convert.ToDecimal(row["ProvisionForAuditFees"]),

                            ProvisionForTaxes =
                                Convert.ToDecimal(row["ProvisionForTaxes"]),

                            ProvisionForGratuity =
                                Convert.ToDecimal(row["ProvisionForGratuity"]),

                            PLLeaveEncashmentProvision =
                                Convert.ToDecimal(row["PLLeaveEncashmentProvision"]),

                            OtherProvisions =
                                Convert.ToDecimal(row["OtherProvisions"]),

                            IsDraft = Convert.ToBoolean(row["IsDraft"]),

                            HierarchyLevel = Convert.ToInt32(row["HierarchyLevel"])
                        });
                    }
                }

                return Json(new
                {
                    Status = 1,
                    Message = "Other Provision records fetched successfully.",
                    Data = provisionList
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log ex here if your project has a logging mechanism

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to fetch Other Provision records."
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult SaveAuditOtherProvision(AuditorOtherProvisionSaveRequest request)
        {
            try
            {
                if (request == null ||
                    request.KVSSId <= 0 ||
                    request.HeaderId <= 0 ||
                    string.IsNullOrWhiteSpace(request.FinancialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Required information is missing."
                    });
                }

                long userId = Convert.ToInt64(Session["UserId"]);
                AuditorModel objModel = new AuditorModel();
                DataTable dt = objModel.SaveAuditOtherProvision(
                    request,
                    userId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(dt.Rows[0]["Status"]),
                        Message = Convert.ToString(dt.Rows[0]["Message"]),
                        OtherProvisionId = Convert.ToInt32(
                            dt.Rows[0]["OtherProvisionId"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save Other Provision."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Status = 0,
                    Message = "Error while saving Other Provision."
                });
            }
        }


        #region Added By Narpat Kumawat Audit MPR Pages

        [HttpGet]
        public JsonResult GetAuditorliabilityHeading(string actionName = "")
        {
            AuditorModel objModal = new AuditorModel(new FileLogger());
            var responce = new APIResponce();
            try
            {
                var ds = objModal.GetAuditorliabilityIncomeHeading(actionName);

                if (ds != null)
                {
                    responce.Data = new
                    {
                        headingData = ds.Tables.Count > 0 ? COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]) : null,
                    };
                    responce.Status = "200";
                    responce.Message = "Success";
                }
                else
                {
                    responce.Status = "404";
                    responce.Message = "Record not founds.";
                }
            }
            catch (Exception ex)
            {
                responce.Status = "500";
                responce.Message = "Internal Server Error.";
            }

            return Json(new { Result = responce }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAuditorAssestExpencesHeading(string actionName = "")
        {

            var responce = new APIResponce();
            try
            {
                var ds = _auditorService.GetAuditorAssestExpencesHeading(actionName);

                if (ds != null)
                {
                    responce.Data = new
                    {
                        headingData = ds.Tables.Count > 0 ? COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]) : null,
                    };
                    responce.Status = "200";
                    responce.Message = "Success";
                }
                else
                {
                    responce.Status = "404";
                    responce.Message = "Record not founds.";
                }
            }
            catch (Exception ex)
            {
                responce.Status = "500";
                responce.Message = "Internal Server Error.";
            }

            return Json(new { Result = responce }, JsonRequestBehavior.AllowGet);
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

                var ds = _auditorService.SaveAuditorLiabilityAndIncomeMaster(model);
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

        [HttpGet]
        public JsonResult GetAuditorliabilityIncomeData()
        {
            var response = new APIResponce();

            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"]);

                string AuditKVSSName = "";
                string auditorData = "[]";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var dt = _societyService.ServiceGetSocietyNameById(KVSSId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        AuditKVSSName = Convert.ToString(dt.Rows[0]["SocietyName"]);
                    }
                    var ds = _auditorService.GetAuditorliabilityIncomeData(KVSSId, FinancialYearName);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        auditorData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                    }
                }

                response.Data = new
                {
                    societyDetail = new
                    {
                        AuditKVSSName,
                        FinancialYearName,
                        KVSSId
                    },
                    auditorData = auditorData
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
        public JsonResult SaveAuditorAssestAndExpences(List<AuditorAssestExpencesMasterModel> model)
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

                var ds = _auditorService.SaveAuditorAssestAndExpencesMaster(model);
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

        [HttpGet]
        public JsonResult GetAuditorAssestExpencesData()
        {
            var responce = new APIResponce();
            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"]);

                string AuditKVSSName = "";
                string auditorData = "[]";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var dt = _societyService.ServiceGetSocietyNameById(KVSSId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        AuditKVSSName = Convert.ToString(dt.Rows[0]["SocietyName"]);
                    }
                    var ds = _auditorService.GetAuditorAssestExpencesData(KVSSId, FinancialYearName);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        auditorData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                    }
                }

                responce.Data = new
                {
                    societyDetail = new
                    {
                        AuditKVSSName,
                        FinancialYearName,
                        KVSSId
                    },
                    auditorData = auditorData
                };

                responce.Status = "200";
                responce.Message = "Success";
            }
            catch (Exception ex)
            {
                responce.Status = "500";
                responce.Message = "Internal Server Error.";
            }
            return Json(new { Result = responce }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetAuditorBankSummaryDetails()
        {
            var response = new APIResponce();

            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"]);

                string AuditKVSSName = "";
                string bankAccountData = "[]";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var dt = _societyService.ServiceGetSocietyNameById(KVSSId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        AuditKVSSName = Convert.ToString(dt.Rows[0]["SocietyName"]);
                    }
                    var ds = _auditorService.GetAuditorBankSummaryData(KVSSId, FinancialYearName);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        bankAccountData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                    }
                }

                response.Data = new
                {
                    societyDetail = new
                    {
                        AuditKVSSName,
                        FinancialYearName,
                        KVSSId
                    },
                    bankAccountData = bankAccountData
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
        public JsonResult GetAuditorSocietyDetails()
        {
            var response = new APIResponce();
            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"] ?? "");
                string AuditKVSSName = "";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var dt = _societyService.ServiceGetSocietyNameById(KVSSId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        AuditKVSSName = Convert.ToString(dt.Rows[0]["SocietyName"]);
                    }
                }

                response.Data = new { societyDetail = new { AuditKVSSName, FinancialYearName, KVSSId } };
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
        public JsonResult GetAuditorBankReconciliationTabWise(int TabNo = 0, int headerId = 0)
        {
            var response = new APIResponce();

            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"]);

                string AuditKVSSName = "";
                string TabWiseData = "[]";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var ds = _auditorService.GetAuditorBankReconciliationTabWise(KVSSId, FinancialYearName, TabNo, headerId);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        TabWiseData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                    }
                }

                response.Data = new
                {
                    societyDetail = new
                    {
                        AuditKVSSName,
                        FinancialYearName,
                        KVSSId
                    },
                    TabWiseData = TabWiseData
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
        public JsonResult GetAuditorBankReconciliotionDetail(int ParentHeaderId = 0)
        {
            var response = new APIResponce();

            try
            {
                int KVSSId = Convert.ToInt32(Session["KVSSId"] ?? 0);
                string FinancialYearName = Convert.ToString(Session["FinancialYear"]);

                string AuditKVSSName = "";
                string bankAccountData = "[]";

                if (KVSSId > 0 && !string.IsNullOrWhiteSpace(FinancialYearName))
                {
                    var dt = _societyService.ServiceGetSocietyNameById(KVSSId);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        AuditKVSSName = Convert.ToString(dt.Rows[0]["SocietyName"]);
                    }
                    var ds = _auditorService.GetAuditorBankAccountDetailData(KVSSId, FinancialYearName, ParentHeaderId);
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        bankAccountData = COMMON_FUNCTION.DataTableToJSONString(ds.Tables[0]);
                    }
                }

                response.Data = new
                {
                    societyDetail = new
                    {
                        AuditKVSSName,
                        FinancialYearName,
                        KVSSId
                    },
                    bankAccountData = bankAccountData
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
        public JsonResult SaveAuditorBankReconciliation(AuditorBankReconciliationModel requestData)
        {
            var ds = new DataSet();
            var response = new APIResponce();
            try
            {
                if (requestData == null)
                {
                    response.Status = "400";
                    response.Message = "No data found.";
                    return Json(new { Result = response });
                }

                switch (requestData.TabNo)
                {
                    case 1:
                        ds = _auditorService.SaveIssuedCheques(requestData);
                        break;

                    case 2:
                        ds = _auditorService.SaveUnclearedCheques(requestData);
                        break;

                    case 3:
                        ds = _auditorService.SaveBankInterest(requestData);
                        break;

                    case 4:
                        ds = _auditorService.SaveDirectDeposits(requestData);
                        break;

                    case 5:
                        ds = _auditorService.SaveBankCharges(requestData);
                        break;

                    case 6:
                        ds = _auditorService.SaveDishonouredCheques(requestData);
                        break;

                    case 7:
                        ds = _auditorService.SaveBankReconciliationSummary(requestData);
                        break;

                    default:
                        response.Status = "400";
                        response.Message = "Invalid Data Please try again.";
                        return Json(new { Result = response });
                }

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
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

            return Json(new { Result = response }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveBankAccountDetails(AuditorBankReconciliationModel requestData)
        {
            var response = new APIResponce();
            try
            {
                if (requestData == null)
                {
                    response.Status = "400";
                    response.Message = "No data found.";
                    return Json(new { Result = response });
                }

                var ds = _auditorService.SaveBankAccountDetails(requestData);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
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

            return Json(new { Result = response }, JsonRequestBehavior.AllowGet);
        }

        #endregion




        [HttpGet]
        [ActionName("GetAppropriationDetails")]
        public string GetAppropriationDetails(int KVSSId, string financialYear)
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

            AuditorModel auditorModel = new AuditorModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetAppropriationDetails(KVSSId, financialYear));
        }

        [HttpPost]
        public int SaveAuditorAppropriation(AuditorAppropriationRequest request)
        {
            if (Session["FinancialYear"] != null)
            {
                request.FinancialYear = Convert.ToString(Session["FinancialYear"]);
            }
            if (Session["KVSSId"] != null && Convert.ToInt32(Session["KVSSId"]) > 0)
            {
                request.KVSSId = Convert.ToInt32(Session["KVSSId"]);
            }

            int result = new AuditorModel().SaveAuditorAppropriation(request);
            return result;
        }

        public JsonResult GetAuditorBSHeaderMaster(int? tabId, int? kvssId, string financialYear)
        {
            try
            {
                // If Session is null, assign the selected KVSS ID
                if (Session["KVSSId"] == null && kvssId > 0)
                {
                    Session["KVSSId"] = kvssId;
                }
                else
                {
                    // Otherwise, use the existing Session value
                    kvssId = Convert.ToInt32(Session["KVSSId"]);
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

                DataSet ds = new AuditorModel().GetAuditorBSHeaderMaster(tabId, kvssId, financialYear);

                var result = new
                {
                    TabList = ds.Tables.Count > 0 ? csCommon.ConvertDataTableToDynamic(ds.Tables[0]) : new List<Dictionary<string, object>>(),

                    HeaderList = ds.Tables.Count > 1 ? csCommon.ConvertDataTableToDynamic(ds.Tables[1]) : new List<Dictionary<string, object>>()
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

        [HttpPost]
        public JsonResult SaveAuditBalanceSheet(AuditAccountOpeningBalanceRequest request)
        {
            try
            {
                if (request == null ||
                    request.Details == null ||
                    request.Details.Count == 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "No balance sheet entries found."
                    });
                }

                // testing 


                if (request == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid request."
                    });
                }

                if (request.Details == null || request.Details.Count == 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "No balance sheet entries found."
                    });
                }

                if (string.IsNullOrWhiteSpace(request.FinancialYear))
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Financial year is required."
                    });
                }

                if (request.KVSSId <= 0 || request.TabId <= 0)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Invalid society or tab selection."
                    });
                }

                // end testing 



                // Get logged-in user from session
                UserEntity loggedInUser =
                    (UserEntity)Session[SessionIdentity.Admin];

                if (loggedInUser == null)
                {
                    return Json(new
                    {
                        Status = 0,
                        Message = "Session expired. Please login again."
                    });
                }

                DataTable dtDetails = new DataTable();

                dtDetails.Columns.Add("HeaderId", typeof(int));
                dtDetails.Columns.Add("OpeningBalance", typeof(decimal));
                dtDetails.Columns.Add("CurrentYearBalance", typeof(decimal));

                foreach (var item in request.Details)
                {
                    dtDetails.Rows.Add(
                        item.HeaderId,
                        item.OpeningBalance,
                        item.CurrentYearBalance
                    );
                }


                DateTime today = DateTime.Today;
                UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];


                // Replace UserId below with your actual logged-in user ID property
                // if it has a different name in UserEntity.
                long userId = _LoggedInUser.UserId;




                DataTable result = new AuditorModel()
                        .SaveAuditBalanceSheet(
                            request.KVSSId,
                            request.TabId,
                            request.FinancialYear,
                            userId,
                            dtDetails
                        );

                if (result != null && result.Rows.Count > 0)
                {
                    return Json(new
                    {
                        Status = Convert.ToInt32(result.Rows[0]["Status"]),
                        Message = Convert.ToString(result.Rows[0]["Message"])
                    });
                }

                return Json(new
                {
                    Status = 0,
                    Message = "Unable to save opening balance."
                });
            }
            catch (Exception ex)
            {

                return Json(new
                {
                    Status = 0,
                    Message = "administrator." + ex.Message.ToString()
                });
            }
        }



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


                DataSet ds = new AuditorModel().GetBudgetDetails(KVSSId, financialYear);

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

        [HttpPost]
        public int SaveBudgetDetails(AuditorBudgetRequest request)
        {
            if (Session["FinancialYear"] != null)
            {
                request.FinancialYear = Convert.ToString(Session["FinancialYear"]);
            }
            if (Session["KVSSId"] != null && Convert.ToInt32(Session["KVSSId"]) > 0)
            {
                request.KVSSId = Convert.ToInt32(Session["KVSSId"]);
            }

            int result = new AuditorModel().SaveBudgetDetails(request);
            return result;
        }

        [HttpGet]
        [ActionName("GetTradeAccountDetails")]
        public string GetTradeAccountDetails(int KVSSId, string financialYear)
        {
             
            AuditorModel auditorModel = new AuditorModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetTradeAccountDetails(KVSSId, financialYear));
        }

        [HttpGet]
        [ActionName("GetProfitAndLossDetails")]
        public string GetProfitAndLossDetails(int KVSSId, string financialYear)
        {

            AuditorModel auditorModel = new AuditorModel();
            return COMMON_FUNCTION.DataTableToJSONWithJSONNet(auditorModel.GetProfitAndLossDetails(KVSSId, financialYear));
        }

    }
}
