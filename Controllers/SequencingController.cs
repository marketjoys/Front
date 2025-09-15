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
    [AdminRole]
    public class SequencingController : Controller
    {
        // GET: Sequencing
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult sequencing()
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SequenceStr", "SeniorityLevel");
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSequenceValues", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                SequenceViewModel data = JsonConvert.DeserializeObject<SequenceViewModel>(readTask.Result);
                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult GetRecords(string SequenceStr)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SequenceStr", SequenceStr);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSequenceValues", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                SequenceViewModel data = JsonConvert.DeserializeObject<SequenceViewModel>(readTask.Result);
                return PartialView("_SequenceView", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult UpdateSequence(string SeqIdSwapWith, string SeqIdSwap, string SwapColumnID, string SwapWithColumnID, string SequenceStr)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("SeqIdSwapWith", SeqIdSwapWith);
            dict.Add("SeqIdSwap", SeqIdSwap);
            dict.Add("SwapColumnID", SwapColumnID);
            dict.Add("SwapWithColumnID", SwapWithColumnID);
            dict.Add("SequenceStr", SequenceStr);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateSequence", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                SequenceViewModel data = JsonConvert.DeserializeObject<SequenceViewModel>(readTask.Result);
                return PartialView("_SequenceView", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }

    }
}