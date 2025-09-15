using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using RestSharp;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{
    public class NotificationController : Controller
    {

        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        [SessionTimeOut]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult NotificationView()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserContext.UserId.ToString());
            dict.Add("TimeZoneId", UserContext.TimeZoneId);
            var JsonData = JsonConvert.SerializeObject(dict);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("NotificationView", content).Result;
            var result = response;
            if (response.IsSuccessStatusCode)
            {

                var readTask = result.Content.ReadAsStringAsync();
                NotificationViewModel model = JsonConvert.DeserializeObject<NotificationViewModel>(readTask.Result);
                return View(model);
            }
            else
            {
                return ViewBag("Error");
            }
        }

        public ActionResult GetNotifications()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserContext.UserId.ToString());
            dict.Add("TimeZoneId", UserContext.TimeZoneId);
            var JsonData = JsonConvert.SerializeObject(dict);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetNotifications", content).Result;
            var result = response;
            if (response.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                return Json(readTask.Result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return ViewBag("Error");
            }
        }
    }
}