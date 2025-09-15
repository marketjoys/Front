using InfoJoy.CommonUtility;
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
    [Authorize]
    [SessionTimeOut]
    [AdminRole]
    public class ClientListController : Controller
    {
        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        // GET: ClientList
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ClientList()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            //var response = RestGetAPICall.RestGetCall(UserID, "ClientList");
            dict.Add("UserID", UserID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ClientList", content).Result;
            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                ClientListModel data = JsonConvert.DeserializeObject<ClientListModel>(readTask.Result);
                return View(data);
            }
            return View();
        }

        public ActionResult ClientProfile(Guid ID)
        {
            //var client = new RestClient(baseURL + "ClientProfile");
            //IRestRequest request = new RestRequest();
            //request.Method = Method.GET;
            //request.RequestFormat = DataFormat.Json;
            //request.AddParameter("ID", ID.ToString());
            //var result = client.Execute(request);

            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("ID", ID.ToString());
            dict.Add("TimeZoneId", UserContext.TimeZoneId);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ClientProfile", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                ListExchangeDataModel data = JsonConvert.DeserializeObject<ListExchangeDataModel>(model);
                var res = data.exchangeDataModel.OrderByDescending(m => m.UploadOnUTC);
                return View(data);
            }


            return View();
        }
        public ActionResult DownloadFile(Guid ExchangeDataID, string FileName)
        {
            //var client = new RestClient(baseURL + "DownloadFile");
            //IRestRequest request = new RestRequest();
            //request.Method = Method.GET;
            //request.RequestFormat = DataFormat.Json;
            //request.AddParameter("ExchangeDataID", ExchangeDataID.ToString());
            //request.AddParameter("FileName", FileName);
            //var result = client.Execute(request);

            var dict = new Dictionary<string, string>();
            dict.Add("ExchangeDataID", ExchangeDataID.ToString());
            dict.Add("FileName", FileName);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadFile", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(data);

            }

            return Json(false);
        }
        public ActionResult DeleteFile(Guid ExchangeDataID, string filename)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("ExchangeDataID", ExchangeDataID.ToString());
            dict.Add("filename", filename);
            var json = JsonConvert.SerializeObject(dict);
            var resultJson = new { Success = "False", Message = "Error Message" };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteFile", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid)
                {
                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgFileDeletedSuccessfully };
                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in data.Message)
                    {
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
                return Json(resultJson, JsonRequestBehavior.AllowGet);
            }


            return Json(null, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateCount(ExchangeDataModel model)
        {

            var json = JsonConvert.SerializeObject(model);
            var resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgErrorMessage };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateCount", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid)
                {
                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgCountUpdatedSuccessfully };

                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in data.Message)
                    {
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
                return Json(resultJson, JsonRequestBehavior.AllowGet);
            }


            return Json(null, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteTenant(Guid TenantId)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("TenantId", TenantId.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var resultJson = new { Success = "False", Message = "Error Message" };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteTenant", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid)
                {
                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgClientDeleteSuccess };
                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in data.Message)
                    {
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
                return Json(resultJson, JsonRequestBehavior.AllowGet);
            }

            return Json(null, JsonRequestBehavior.AllowGet);
        }

    }
}