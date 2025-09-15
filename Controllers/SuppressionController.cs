using Architecture.Foundation.DataValidator;
using InfoJoy.CommonUtility;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using LumenWorks.Framework.IO.Csv;
using Microsoft.ServiceBus.Messaging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    [SessionTimeOut]
    [TenantRole]
    public class SuppressionController : Controller
    {
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        // GET: Suppression
        [HttpGet]

        public ActionResult UploadSuppression()
        {
            var userid = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserId", userid);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionList", content).Result;
            var res = response;

            SuppressionListModel Model = new SuppressionListModel();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                Model.SuppListName = result;
            }
            var cont = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetDomainSuppressionList", cont).Result;

            if (resp.IsSuccessStatusCode)
            {
                var readTask = resp.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                Model.DomainSuppListName = results;
            }




            return View(Model);
        }
        [HttpPost]
        public ActionResult UploadDomainSuppression(HttpPostedFileBase file, string newlistname_Domain, string DDLDomain)
        {
            if (file != null)
            {
                if (DDLDomain.ToLower() == "new" && newlistname_Domain == "")
                {
                    ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;
                }
                else if (file.FileName.EndsWith(".csv"))
                {
                    var stream = file.InputStream;
                    var csvTable = new DataTable();
                    using (var csvReader =
                    new CsvReader(new StreamReader(stream), true))
                    {
                        csvTable.Load(csvReader);
                        csvTable = csvTable.Rows.Cast<DataRow>().Where(row => !row.ItemArray.All(field => field is System.DBNull || string.Compare((field as string).Trim(), string.Empty) == 0)).CopyToDataTable();
                    }

                    var userid = Session["UserId"].ToString();
                    if (csvTable.Columns.Count > 1)
                    {

                        var dict = new Dictionary<string, string>();
                        dict.Add("UserId", userid);
                        var json = JsonConvert.SerializeObject(dict);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionList", content).Result;
                        var res = response;
                        SuppressionListModel Model = new SuppressionListModel();
                        if (res.IsSuccessStatusCode)
                        {
                            var readTask = res.Content.ReadAsStringAsync();
                            var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                            Model.SuppListName = result;
                        }

                        //var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(Resp.Content);
                        var cont = new StringContent(json, Encoding.UTF8, "application/json");
                        HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetDomainSuppressionList", cont).Result;

                        if (resp.IsSuccessStatusCode)
                        {
                            var readTask = resp.Content.ReadAsStringAsync();
                            var results = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                            Model.DomainSuppListName = results;
                        }
                        //var Respp = RestGetAPICall.RestGetCall(userid, "GetDomainSuppressionList");
                        //var res = JsonConvert.DeserializeObject(Resp.Content);
                        //var results = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(Respp.Content);
                        //Model.DomainSuppListName = results;
                        //Model.SuppListName = result;
                        ModelState.AddModelError(string.Empty, "Upload failed");
                        return View("UploadSuppression", Model);
                    }
                    SuppressionEntity Entity = new SuppressionEntity();
                    Entity.IsDomain = true;
                    Entity.ValidateOperation = ValidateOperations.CustomOperation2;
                    if (newlistname_Domain == "")
                    {
                        Entity.IsNewList = false;
                        Entity.listname = DDLDomain;
                    }
                    else
                    {
                        Entity.IsNewList = true;
                        Entity.listname = newlistname_Domain;
                    }
                    Entity.CreatedBy = userid;
                    Entity.IsLastRecord = false;

                    Task.Run(() => SendToQueue(Entity, csvTable));
                    ViewBag.StatusMsg = InfoJoyResourceFile.MsgSuppUploadProcessing;

                }
                else
                    ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;
                return Redirect(Request.UrlReferrer.ToString());
            }
            else
            {
                var message = InfoJoyResourceFile.MsgSelectFileAlert;
                ModelState.AddModelError(string.Empty, message);
                return View();
            }

        }
        [HttpPost]
        public ActionResult UploadEmailSuppression(HttpPostedFileBase file, string newlistname_email, string DDLEmail)
        {
            var userid = Session["UserId"].ToString();
            if (DDLEmail.ToLower() == "new" && newlistname_email == "")
            {
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;
            }
            else if (file.FileName.EndsWith(".csv"))
            {
                var stream = file.InputStream;
                var csvTable = new DataTable();
                using (var csvReader =
                new CsvReader(new StreamReader(stream), true))
                {
                    csvTable.Load(csvReader);
                    csvTable = csvTable.Rows.Cast<DataRow>().Where(row => !row.ItemArray.All(field => field is System.DBNull || string.Compare((field as string).Trim(), string.Empty) == 0)).CopyToDataTable();
                }


                SuppressionEntity Entity = new SuppressionEntity();
                Entity.IsDomain = false;
                Entity.ValidateOperation = ValidateOperations.CustomOperation1;
                if (newlistname_email == "")
                {
                    Entity.IsNewList = false;
                    Entity.listname = DDLEmail;
                }
                else
                {
                    Entity.IsNewList = true;
                    Entity.listname = newlistname_email;
                }
                Entity.CreatedBy = userid;
                Entity.IsLastRecord = false;

                Task.Run(() => SendToQueue(Entity, csvTable));
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgSuppUploadProcessing;

            }
            else
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;


            var dict = new Dictionary<string, string>();
            dict.Add("UserId", userid);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionList", content).Result;
            var res = response;

            SuppressionListModel Model = new SuppressionListModel();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                Model.SuppListName = result;
            }
            var cont = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetDomainSuppressionList", cont).Result;

            if (resp.IsSuccessStatusCode)
            {
                var readTask = resp.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                Model.DomainSuppListName = results;
            }
            return View("UploadSuppression", Model);

        }
        [HttpPost]
        public ActionResult UploadSuppression(HttpPostedFileBase file, string IsEmail,
            string newlistname, string DDLValueBulkDomain, string DDLValueBulkEmail)
        {

            if ((IsEmail.ToLower() == "true") && (DDLValueBulkEmail.ToLower() == InfoJoyResourceFile.MsgSelectOptionAlert) || (IsEmail.ToLower() == "false") && (DDLValueBulkDomain.ToLower() == InfoJoyResourceFile.MsgSelectOptionAlert))
            {
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;
            }
            else if (file.FileName.EndsWith(".csv"))
            {
                var stream = file.InputStream;
                var csvTable = new DataTable();
                using (var csvReader =
                new CsvReader(new StreamReader(stream), true))
                {
                    csvTable.Load(csvReader);
                    csvTable = csvTable.Rows.Cast<DataRow>().Where(row => !row.ItemArray.All(field => field is System.DBNull || string.Compare((field as string).Trim(), string.Empty) == 0)).CopyToDataTable();
                }
                var userid = Session["UserId"].ToString();
                if (csvTable.Columns.Count > 1)
                {
                    var dict = new Dictionary<string, string>();
                    dict.Add("UserId", userid);
                    var json = JsonConvert.SerializeObject(dict);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionList", content).Result;
                    var res = response;
                    SuppressionListModel Model = new SuppressionListModel();
                    if (res.IsSuccessStatusCode)
                    {
                        var readTask = res.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                        Model.SuppListName = result;
                    }

                    //var result = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(Resp.Content);
                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetDomainSuppressionList", content).Result;

                    if (resp.IsSuccessStatusCode)
                    {
                        var readTask = resp.Content.ReadAsStringAsync();
                        var results = JsonConvert.DeserializeObject<Dictionary<Guid, string>>(readTask.Result);
                        Model.DomainSuppListName = results;
                    }
                    ModelState.AddModelError(string.Empty, "Upload failed");
                    return View("UploadSuppression", Model);
                }


                SuppressionEntity Entity = new SuppressionEntity();


                if (IsEmail.ToLower() == "true")
                {
                    Entity.IsDomain = false;
                    Entity.ValidateOperation = ValidateOperations.CustomOperation1;
                    if (newlistname == "")
                    {
                        Entity.IsNewList = false;
                        Entity.listname = DDLValueBulkEmail;
                    }
                    else
                    {
                        Entity.IsNewList = true;
                        Entity.listname = newlistname;
                    }
                }
                else
                {
                    Entity.IsDomain = true;
                    Entity.ValidateOperation = ValidateOperations.CustomOperation2;
                    if (newlistname == "")
                    {
                        Entity.IsNewList = false;
                        Entity.listname = DDLValueBulkDomain;
                    }
                    else
                    {
                        Entity.IsNewList = true;
                        Entity.listname = newlistname;
                    }

                }
                Entity.CreatedBy = userid;
                Entity.IsLastRecord = false;

                Task.Run(() => SendToQueue(Entity, csvTable));
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgSuppUploadProcessing;
            }

            else
                ViewBag.StatusMsg = InfoJoyResourceFile.MsgUploadFailed;
            return Redirect(Request.UrlReferrer.ToString());
            //return View();
        }

        public void SendToQueue(SuppressionEntity Entity, DataTable Table)
        {
            var count = Table.Rows.Count;
            foreach (DataRow row in Table.Rows)
            {
                if (count == 1)
                {
                    Entity.IsLastRecord = true;
                }
                if (Entity.IsDomain)
                    Entity.DomainValue = row.ItemArray.ElementAt(0).ToString();
                else
                    Entity.EmailValue = row.ItemArray.ElementAt(0).ToString();
                var message = new BrokeredMessage(Entity);
                SuppressionQueueConnector.QueueClient.Send(message);
                count--;
            }
        }
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult DisplaySuppression()
        {

            var userid = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", userid);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionListByUserId", content).Result;
            var res = response;
            List<SuppressionListEntity> result;
            SuppressionListModel obj = new SuppressionListModel();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<SuppressionListEntity>>(readTask.Result);
                obj.SuppListWithCount = result;
            }

            return View(obj);
        }
        [HttpPost]
        public JsonResult AddSuppression(SuppressionEntity data)
        {
            data.CreatedBy = Session["UserId"].ToString();
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddSuppression", content).Result;
            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                return Json(readTask.Result);
            }
            return Json("Error! Unable to add");
        }
        public JsonResult GetDomainSuppression()
        {
            var userid = Session["UserId"].ToString();
            var json = JsonConvert.SerializeObject(userid);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetDomainSuppressionList", content).Result;
            var res = response;
            List<SuppressionListEntity> result;
            Task<string> readTask = null;
            if (res.IsSuccessStatusCode)
            {
                readTask = res.Content.ReadAsStringAsync();
            }

            return Json(readTask.Result);
        }
        public ActionResult GetSuppressionDetails(string SuppListId, bool Is_Email)
        {
            var obj = new SuppressionListModel();
            if (!string.IsNullOrEmpty(SuppListId))
            {
                var userid = Session["UserId"].ToString();
                var dict = new Dictionary<string, string>();
                dict.Add("ListId", SuppListId);
                dict.Add("IsEmail", Is_Email.ToString());
                var json = JsonConvert.SerializeObject(dict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionDetails", content).Result;
                var res = response;
                if (res.IsSuccessStatusCode)
                {
                    var readTask = res.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<List<SuppressionDetailEntity>>(readTask.Result);
                    var list = result.Select(x => new SuppressionDetailModel()
                    {
                        SuppressionDetailID = x.SuppressionDetailID,
                        SuppressionListID = x.SuppressionListID,
                        EmailOrDomain = x.EmailOrDomain
                    });
                    Session["EmailSuppressionDownload"] = list;

                    obj.ListID = SuppListId;
                    foreach (var item in list)
                    {
                        obj.Details.Add(item);
                    }
                }
            }
            if (Is_Email)
                return PartialView("_EmailSuppressionDisplay", obj);
            else
                return PartialView("_DomainSuppressionDisplay", obj);
        }
        public JsonResult DeleteSuppressionList(string SuppListId, bool Is_Email)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("ListId", SuppListId);
            dict.Add("IsEmail", Is_Email.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteSuppressionList", content).Result;
            var res = response;
            Task<string> readTask = null;
            if (res.IsSuccessStatusCode)
            {
                readTask = res.Content.ReadAsStringAsync();
            }
            return Json(readTask.Result);
        }
        public JsonResult DeleteSuppressionRecords(string SuppressionDetailID, bool Is_Email)
        {

            var dict = new Dictionary<string, string>();
            dict.Add("ListId", SuppressionDetailID);
            dict.Add("IsEmail", Is_Email.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteSuppressionRecords", content).Result;
            var res = response;
            Task<string> readTask = null;
            if (res.IsSuccessStatusCode)
            {
                readTask = res.Content.ReadAsStringAsync();
            }
            return Json(readTask.Result);
        }

        public JsonResult DownloadSuppressionList(string SuppListId, bool Is_Email)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("ListId", SuppListId);
            dict.Add("IsEmail", Is_Email.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetSuppressionDetails", content).Result;
            var res = response;
            List<SuppressionDetailEntity> obj = new List<SuppressionDetailEntity>();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                obj = JsonConvert.DeserializeObject<List<SuppressionDetailEntity>>(readTask.Result);
            }


            DataTable table = CommonUtility.DataTableToCSV.ToDataTable(obj);
            table.Columns.Remove("SuppressionDetailID");
            table.Columns.Remove("SuppressionListID");
            if (Is_Email)
                table.Columns["EmailOrDomain"].ColumnName = "Email";
            else
                table.Columns["EmailOrDomain"].ColumnName = "Domain";
            var bytecontent = DataTableToCSV.DataTableToCsv(table);
            var jsonResult = Json(bytecontent, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
    }
}