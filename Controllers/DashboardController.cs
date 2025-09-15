using System.Collections.Generic;
using System.Web.Mvc;
using InfoJoy.WebUI.Models;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using RestSharp;
using InfoJoy.Data;
using System.Configuration;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    [SessionTimeOut]
    public class DashboardController : Controller
    {

        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        // GET: Dashboard
        [AdminRole]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult DashboardView()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DashboardView", content).Result;
            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                DashboardModel data = JsonConvert.DeserializeObject<DashboardModel>(readTask.Result);
                return View(data);
            }

            return View();
        }
        [TenantRole]
        public ActionResult UserDashboardView()
        {
            var Role = Session["UserRole"];
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();


            HttpResponseMessage response;
            if (Role.Equals("Admin"))
            {
                dict.Add("TenantID", UserContext.TenantId.ToString());
                var json = JsonConvert.SerializeObject(dict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                response = GlobalVariable.webapiclient.PostAsync("TenantDashboardView", content).Result;
            }
            else
            {
                dict.Add("UserID", UserID);
                var json = JsonConvert.SerializeObject(dict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                response = GlobalVariable.webapiclient.PostAsync("UserDashboardView", content).Result;
            }

            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                UserDashboardModel data = JsonConvert.DeserializeObject<UserDashboardModel>(readTask.Result);
                return View(data);
            }
            return View();
            //}
        }
    }
}