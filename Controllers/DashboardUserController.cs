using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    public class DashboardUserController : Controller
    {
        //GET: DashboardUser

        [TenantRole]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult UserDashboardView()
        {
            var Role = Session["UserRole"].ToString();
            var UserID = Session["UserId"].ToString();
            var UserContext = Session["UserContext"] as UserDetails;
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
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                UserDashboardModel data = JsonConvert.DeserializeObject<UserDashboardModel>(model);
                return View(data);
            }
            return View();
            //}
        }
    }
}