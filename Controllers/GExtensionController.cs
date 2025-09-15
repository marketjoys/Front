using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{

    public class GExtensionController : Controller
    {
        // GET: GExtension
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public ActionResult CheckLoginGetData()
        {
            if (Session["UserId"] != null)
            {
                return Json(true);
            }
            else
                return Json(false);
        }
        [HttpPost]
        [Authorize]
        public ActionResult GetContactForExtention(string compname, string fullname, bool Getemail)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var dictionary = new Dictionary<string, string>();
            dictionary.Add("TenantID", UserContext.TenantId.ToString());
            var Jsonobj = JsonConvert.SerializeObject(dictionary);
            var content = new StringContent(Jsonobj, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", content).Result;

            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                int credit = JsonConvert.DeserializeObject<int>(readTask.Result);
                if (credit >= 1 || !Getemail)
                {
                    var UserID = UserContext.UserId;
                    var dict = new Dictionary<string, string>();
                    dict.Add("userid", UserID.ToString());
                    dict.Add("fullname", fullname);
                    dict.Add("compname", compname);
                    dict.Add("tenantid", UserContext.TenantId.ToString());
                    dict.Add("Getemail", Getemail.ToString());
                    var data = JsonConvert.SerializeObject(dict);
                    var cont = new StringContent(data, Encoding.UTF8, "application/json");
                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GoogleExtensionApi/GetContactDetailsForExtension", cont).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var read = resp.Content.ReadAsStringAsync();
                        var contactsdata = JsonConvert.DeserializeObject<List<ExtensionContactViewModel>>(read.Result);
                        if (contactsdata.Count > 0)
                        {
                            var contactdata = contactsdata.FirstOrDefault();
                            return Json(contactdata);
                        }
                        return Json(false);
                    }
                    return Json(false);
                }
                else
                    return Json("Insufficient credit");
            }
            return Json("Error");
        }
        public ActionResult SaveContactintoMylist(string LeadProfileId, string MyListid, bool contactviewed)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var dict = new Dictionary<string, string>();
            dict.Add("RecordsID", LeadProfileId);
            dict.Add("MyListid", MyListid);
            dict.Add("tenantid", UserContext.TenantId.ToString());
            dict.Add("contactviewed", contactviewed.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MyListApi/AddSingleRecordExtension", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var res = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }

    }
}