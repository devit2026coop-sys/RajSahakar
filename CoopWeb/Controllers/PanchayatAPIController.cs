using AgriIfarms.Models;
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
using System.Net.Http;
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
    public class PanchayatAPIController : BaseController
    {
        UserEntity _LoggedInUser = (UserEntity)System.Web.HttpContext.Current.Session[SessionIdentity.Admin];
        AuditorModel _auditorService = new AuditorModel(new FileLogger());
        SocietyModel _societyService = new SocietyModel(new FileLogger());
        // GET: Auditor
       
        [HttpGet]
        public ActionResult Panchayat()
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

        public ActionResult PanchayatData()
        {

            RajMasterModel ObjRMM = new RajMasterModel(new DBLogger());

           // string IsModifyDate = ObjRMM.GetRajMasterModificationDate(58);

            string URL = @"https://api.sewadwaar.rajasthan.gov.in/app/live/master/getmasterdata/service?client_id=822bf4e23d7d9892f31cd6baf7014bbc";

            RajmasterDataResponce model = new RajmasterDataResponce();

            model.Username = "Doit";

            model.Password = "Doit@123";

            model.ProjectCode = "CK1KD0A3OP";

            model.MasterDataID = 55; //   58  for  GP ,  59 for village ,  55  for block 

            model.IsActive = 1;

            model.IsNew = true;

            //model.ModificationDate = IsModifyDate;

            model.ModificationDate = "01-01-2017";

            using (var client = new HttpClient())

            {

                client.BaseAddress = new Uri(URL);

                var Res = client.PostAsJsonAsync<RajmasterDataResponce>("", model);

                Res.Wait();

                var result = Res.Result;

                if (result.IsSuccessStatusCode)

                {

                    var EmpResponse = result.Content.ReadAsStringAsync().Result;

                    //RajMasterModel ObjRMM = new RajMasterModel(new DBLogger());
                    int MasterDataID = 55;  //   58  for  GP ,  59 for village ,  55  for block 
                    string IsModifyDate = "0";
                    ObjRMM.SaveRajMasterData(MasterDataID, EmpResponse, IsModifyDate);

                }

            }

            return View();
        }

        [HttpPost]
        public string RajMasterData(int MasterDataID, string modifiDate)
        {
             
            return "";

        }


    }

    class RajmasterDataResponce
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ProjectCode { get; set; }
        public int MasterDataID { get; set; }
        public bool IsNew { get; set; }
        public int IsActive { get; set; }
        public string ModificationDate { get; set; }
    }
}
