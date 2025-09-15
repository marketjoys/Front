using InfoJoy.BusinessLayer;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{
    [SessionTimeOut]
    public class MyDownloadsController : Controller
    {

        // GET: MyListDownload
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult GetMyDownload()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MydownloadsView", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                MyDownloadsViewModel data = JsonConvert.DeserializeObject<MyDownloadsViewModel>(readTask.Result);
                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult DeleteDownload(string MyDownloadID, string DownloadName)
        {

            var dict = new Dictionary<string, string>();
            dict.Add("MyDownloadID", MyDownloadID);
            dict.Add("DownloadName", DownloadName);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeletemyDownload", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                return Json(readTask.Result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
    }
}