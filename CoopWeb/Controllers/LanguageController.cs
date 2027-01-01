using Cooperative.Filters;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cooperative.Controllers
{
    [Error]
    [CustomAuthentication]
    public class LanguageController : BaseController
    {
        // Change Language ("English" to "Hindi" and Vice Versa)
        [HttpGet]
        public ActionResult ChangeLanguage(string id, string returnURL)
        {
            // Validate language ID
            string[] allowedCultures = { "hi-IN", "en-US" };

            if (string.IsNullOrWhiteSpace(id) ||
                !allowedCultures.Contains(id, StringComparer.OrdinalIgnoreCase))
            {
                id = "en-US";
            }

            id = CultureHelper.GetImplementedCulture(id);

            HttpCookie cookie = Request.Cookies[SessionIdentity.Culture];

            if (cookie != null)
                cookie.Value = id;   // update cookie value
            else
            {
                cookie = new HttpCookie(SessionIdentity.Culture);
                cookie.Value = id;
                cookie.Expires = DateTime.Now.AddYears(1);
            }
            Response.Cookies.Add(cookie);
            if (!string.IsNullOrWhiteSpace(returnURL) &&  Url.IsLocalUrl(returnURL))
                return Redirect(returnURL);
            else
                return Redirect(String.Format("/Error/General"));
        }
    }
}