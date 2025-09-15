using System;
using System.Collections.Generic;
using System.Web.Mvc;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using InfoJoy.Data;
using InfoJoy.CommonUtility;
using RestSharp;
using System.Configuration;

namespace InfoJoy.WebUI.Controllers
{
    [SessionTimeOut]
    [AdminRole]
    public class FileUploadHistoryController : Controller
    {
        // GET: FileUploadHistory

        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        [HttpGet]
        public ActionResult GetFileUploadHistory()
        {
            var UserID = Session["UserId"].ToString();
            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID);
            dict.Add("TimeZoneId", UserContext.TimeZoneId);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetFileUploadHistory", content).Result;
            var result = response;

            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                FileHistoryListModel data = JsonConvert.DeserializeObject<FileHistoryListModel>(readTask.Result);
                return View(data);
            }
            return View();
        }

        [HttpPost]
        public JsonResult GetHistory(Guid FileID, string FileType, int RecordCount)
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("FileID", FileID.ToString());
            dict.Add("FileType", FileType);
            dict.Add("RecordCount", RecordCount.ToString());
            dict.Add("UserID", UserID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetHistory", content).Result;
            var result = response;

            dynamic data;
            ModelState.Clear();
            if (result.IsSuccessStatusCode)
            {

                if (FileType == "upload")
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<FileDetailsUploadModel>(readTask.Result);
                }
                else
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<FileDetailsUpdateModel>(readTask.Result);
                }
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetUploadHistoryDateWise(string StartDate, string EndDate, string FileType)
        {

            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("UserId", UserContext.UserId.ToString());
            dict.Add("StartDate", String.IsNullOrEmpty(StartDate) ? DateTime.Today.ToString() : StartDate);
            dict.Add("EndDate", String.IsNullOrEmpty(EndDate) ? DateTime.Today.ToString() : EndDate);
            dict.Add("FileType", String.IsNullOrEmpty(FileType) ? "Upload" : FileType);
            dict.Add("TimeZoneId", UserContext.TimeZoneId.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetUploadHistoryDateWise", content).Result;
            var result = response;
            ModelState.Clear();
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                FileHistoryListModel data = JsonConvert.DeserializeObject<FileHistoryListModel>(model);
                if (FileType.Equals("Upload"))
                {
                    return PartialView("_UploadFileHistory", data);
                }
                else
                {
                    return PartialView("_UpdateFileHistory", data);
                }
            }
            return View("GetFileUploadHistory");
        }
        [HttpPost]
        public JsonResult DownloadReport(Guid FileID)
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("FileID", FileID.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadReport", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                if (string.IsNullOrEmpty(model))
                {
                    //  var resultJson = new { Success = "False", Message = "File doesn't contain data!" };
                    var resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgFileDoesntContainData };
                    var jsonResult = Json(resultJson, JsonRequestBehavior.AllowGet);
                    return jsonResult;
                }
                else
                {
                    var data = JsonConvert.DeserializeObject<byte[]>(model);
                    var resultJson = new { Success = "True", Data = data };
                    var jsonResult = Json(resultJson, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
            }
            return Json(null, JsonRequestBehavior.AllowGet);
        }
    }
}