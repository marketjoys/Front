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
    [SessionTimeOut]
    public class DownloadHistoryController : Controller
    {
        // GET: DownloadHistory
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult GetDownloadHistory()
        {
            var Role = Session["UserRole"].ToString();
            if (Role.Equals("SuperAdmin"))
            {
                return RedirectToAction("AccessDenied", "Error");
            }
            else
            {

                var UserContext = Session["UserContext"] as UserDetails;
                var UserID = Session["UserId"].ToString();
                var dict = new Dictionary<string, string>();
                dict.Add("UserID", UserID);
                dict.Add("TimeZoneId", UserContext.TimeZoneId);

                var json = JsonConvert.SerializeObject(dict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetDownloadHistory", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    var model = readTask.Result;
                    ListDownloadHistoryModel data = JsonConvert.DeserializeObject<ListDownloadHistoryModel>(model);
                    return View(data);
                }
                return View();
            }
        }
        public ActionResult DownloadLeadReport(Guid FileID)
        {
            var dict = new Dictionary<string, Guid>();
            dict.Add("FileID", FileID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadLeadReport", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                var data = JsonConvert.DeserializeObject<string>(model);
                var resultJson = new { Success = "True", Data = data };
                var jsonResult = Json(resultJson, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = int.MaxValue;                
                return jsonResult;
            }
            return View();
        }
        public ActionResult DeleteDownload(string FileID, bool IsLead, string DownloadName)
        {

            var dict = new Dictionary<string, string>();
            dict.Add("FileID", FileID);
            dict.Add("DownloadName", DownloadName);
            dict.Add("IsLead", IsLead.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteDownload", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                var data = JsonConvert.DeserializeObject<Result>(model);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = int.MaxValue;                
                return jsonResult;
            }
            return View();
        }
        public ActionResult DownloadCompanyReport(Guid FileID)
        {
            var dict = new Dictionary<string, Guid>();
            dict.Add("FileID", FileID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadCompanyReport", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                var data = JsonConvert.DeserializeObject<string>(model);
                var resultJson = new { Success = "True", Data = data };
                var jsonResult = Json(resultJson, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            return View();
        }
    }
}