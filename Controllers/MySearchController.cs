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
    [TenantRole]
    public class MySearchController : Controller
    {     // GET: MySearch
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult Searches()
        {
            //var UserID = Session["UserId"].ToString();
            //var dict = new Dictionary<string, string>();
            //dict.Add("UserID", UserID);
            var model = Session["UserContext"] as UserDetails;
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("Searches", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                MySearchesViewModel data = JsonConvert.DeserializeObject<MySearchesViewModel>(readTask.Result);
                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult SaveContactSearch(string SearchName, UserSearchModel model)
        {
            var Modeldata = new SaveSearchModel();
            var detail = Session["UserContext"] as UserDetails;
            //var Data = JsonConvert.SerializeObject(model);
            Modeldata.searchparam = model;
            Modeldata.SearchName = SearchName;
            Modeldata.userid = detail.UserId.ToString();
            //var dict = new Dictionary<string, string>();
            //dict.Add("SearchName", SearchName);
            //dict.Add("SearchParam", Data);
            var json = JsonConvert.SerializeObject(Modeldata);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SaveContactSearch", content).Result;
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

        public ActionResult SaveAccountSearch(string SearchName, UserSearchModel model)
        {
            //var Data = JsonConvert.SerializeObject(model);
            //var dict = new Dictionary<string, string>();
            //dict.Add("SearchName", SearchName);
            //dict.Add("SearchParam", Data);
            SaveSearchModel data = new SaveSearchModel();
            var detail = Session["UserContext"] as UserDetails;
            data.searchparam = model;
            data.SearchName = SearchName;
            data.userid = detail.UserId.ToString();
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SaveAccountSearch", content).Result;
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

        public ActionResult DeleteSavedSearch(string SearchID)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SearchID", SearchID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteSavedSearch", content).Result;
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

        public ActionResult GetLeadSearchesCount(string SearchID, string SearchParam)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SearchParam", SearchParam);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetLeadSearchesCount", content).Result;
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
        public ActionResult GetCompanySearchesCount(string SearchID, string SearchParam)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SearchID", SearchID);
            dict.Add("SearchParam", SearchParam);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetCompanySearchesCount", content).Result;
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