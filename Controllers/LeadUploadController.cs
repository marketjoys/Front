using Architecture.Foundation.DataValidator;
using InfoJoy.CommonUtility;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using LumenWorks.Framework.IO.Csv;
using Microsoft.ServiceBus;
using Microsoft.ServiceBus.Messaging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
namespace InfoJoy.WebUI
{
    [Authorize]
    [SessionTimeOut]
    [AdminRole]
    public class LeadUploadController : Controller
    {
        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        List<Tuple<int, string, string>> ValidationErrors;
        List<ListLeadEntity> importLeads = new List<ListLeadEntity>();
        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult UploadFile()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserId", UserID);
            var model = new List<StatusModel>();
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetUploadFileHistoryProgressBar", content).Result;
            var result = response;
            var obj = new UploadFileModel();
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var data = readTask.Result;
                model = JsonConvert.DeserializeObject<List<StatusModel>>(data);
                obj.Status = model;
            }
            return View(obj);
            //return View();

        }

        [HttpPost]
        public ActionResult UploadFile(HttpPostedFileBase files, string UploadType)
        {
            if (files != null)
            {
                if (ModelState.IsValid)
                {
                    var model = new UploadFileModel();
                    var UserID = Session["UserId"].ToString();

                    var dict_1 = new Dictionary<string, string>();
                    dict_1.Add("UserId", UserID);
                    var modeldata = new List<StatusModel>();
                    var jsn = JsonConvert.SerializeObject(dict_1);
                    var cntent = new StringContent(jsn, Encoding.UTF8, "application/json");
                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetUploadFileHistoryProgressBar", cntent).Result;
                    var result = resp;

                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        var data = readTask.Result;
                        modeldata = JsonConvert.DeserializeObject<List<StatusModel>>(data);

                        model.Status = modeldata;

                    }
                    var enumvalue = (LeadFieldsEnum)Enum.Parse(typeof(LeadFieldsEnum), UploadType, true);
                    var EnumVal = Convert.ToInt32(enumvalue);



                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    dict.Add("EnumVal", EnumVal.ToString());
                    var json = JsonConvert.SerializeObject(dict);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetUploadfields", content).Result;
                    var result1 = response;


                    List<LeadFields> Header = null;
                    if (result1.IsSuccessStatusCode)
                    {
                        var readTask = result1.Content.ReadAsStringAsync();
                        Header = JsonConvert.DeserializeObject<List<LeadFields>>(readTask.Result);
                    }
                    //var Header = BusinessFactory.CreateLeadManagerBL().GetUploadfields(EnumVal);
                    var userid = Session["UserId"];
                    var filesize = files.ContentLength;

                    if (files != null && files.ContentLength > 0)
                    {
                        if (files.FileName.EndsWith(".csv"))
                        {
                            Session["UploadedFile"] = files.FileName;
                            var stream = files.InputStream;
                            var csvTable = new DataTable();

                            using (var csvReader =
                            new CsvReader(new StreamReader(stream), true))
                            {
                                csvTable.Load(csvReader);
                                csvTable = csvTable.Rows.Cast<DataRow>().Where(row => !row.ItemArray.All(field => field is System.DBNull || string.Compare((field as string).Trim(), string.Empty) == 0)).CopyToDataTable();
                                Session["CsvTable"] = csvTable;
                            }
                            var AllowedRecords = ConfigurationManager.AppSettings["AllowedRecords"];
                            if (csvTable.Rows.Count > Int32.Parse(AllowedRecords))
                            {
                                string message = string.Format(InfoJoyResourceFile.MsgMaxRecordsCsv);
                                ModelState.AddModelError(string.Empty, message);
                            }

                            else
                            {

                                model.dt = csvTable.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                                model.LeadLists = new Dictionary<Guid, string>();
                                foreach (var items in Header)
                                {
                                    model.Headerslist.Add(items.LeadField.ToString(), items.LeadField.ToString());
                                }
                                model.UploadType = UploadType;
                                model.Size = filesize;
                                ViewBag.Size = filesize;
                                ViewBag.FileName = files.FileName;
                                ViewBag.RecordCount = csvTable.Rows.Count;
                                ViewBag.UploadType = UploadType;
                                return View(model);
                            }

                        }
                        else
                        {
                            var message = InfoJoyResourceFile.MsgSelectCsv;
                            ModelState.AddModelError(string.Empty, message);
                        }
                    }
                    else
                    {
                        var message = InfoJoyResourceFile.MsgSelectFileAlert;
                        ModelState.AddModelError(string.Empty, message);
                    }
                }
                return View();
            }
            else
            {
                var message = InfoJoyResourceFile.MsgSelectFileAlert;
                ModelState.AddModelError(string.Empty, message);
                return View();
            }
        }
        [HttpPost]
        public ActionResult ImportFile(HeaderList list, string FileSize, string UploadType)
        {
            var HistoryId = Guid.NewGuid();
            var enumvalue = (LeadFieldsEnum)Enum.Parse(typeof(LeadFieldsEnum), UploadType, true);
            var EnumVal = Convert.ToInt32(enumvalue);
            List<ListLeadEntity> leadList = new List<ListLeadEntity>();
            var leadsImportTable = new DataTable();
            var userid = Session["UserId"];
            var file = Session["UploadedFile"];
            Session["UploadedFile"] = "";
            var leadsTable = (DataTable)Session["CsvTable"];
            foreach (var item in list.headers)
            {
                if (!leadsImportTable.Columns.Contains(item.header_name))
                {
                    var columnname = item.header_name.ToString();
                    leadsImportTable.Columns.Add(item.header_name);
                }
            }
            ValidationErrors = new List<Tuple<int, string, string>>();
            int rowNo = 0;
            var UploadHistory = new UploadHistoryEntity()
            {
                FileUploadHistoryId = HistoryId.ToString(),
                Size = FileSize,
                UploadBy = userid.ToString(),
                UploadOnUTC = DateTime.UtcNow.ToString(),
                RecordCount = leadsTable.Rows.Count,
                FileName = file.ToString(),
                FileTypeId = EnumVal
            };

            var json2 = JsonConvert.SerializeObject(UploadHistory);
            var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
            HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("SetUploadHistory", content2).Result;
            var res2 = response2;
            var result1 = new Result();



            if (res2.IsSuccessStatusCode)
            {
                var readTask = res2.Content.ReadAsStringAsync();
                result1 = JsonConvert.DeserializeObject<Result>(readTask.Result);
            }
            //var result1 = BusinessFactory.CreateLeadManagerBL().SetUploadHistory(UploadHistory);

            foreach (DataRow row in leadsTable.Rows)
            {
                ListLeadEntity entity = new ListLeadEntity();
                var rowData = string.Empty;
                DataRow currRow = leadsImportTable.NewRow();
                foreach (var item in list.headers)
                {
                    rowData = row.ItemArray.ElementAt(item.column_no).ToString();
                    currRow[item.header_name] = rowData;
                    var columnname = item.header_name;
                    if (columnname.Contains(" "))
                    {
                        columnname = columnname.Replace(" ", "");
                    }
                    var result = RowColumnMapping(entity, columnname.ToString().Trim(), rowData.ToString().Trim(), rowNo);
                }
                entity.CreatedBy = userid.ToString();
                entity.CreatedOn = DateTime.UtcNow;
                entity.UploadHistoryId = HistoryId;
                if (EnumVal == 1)
                    entity.UploadOperation = UploadOperationEnum.UploadLead; //Upload Lead
                else if (EnumVal == 2)
                    entity.UploadOperation = UploadOperationEnum.UpdateLead; //Update Lead
                else if (EnumVal == 3)
                    entity.UploadOperation = UploadOperationEnum.UploadCompany; //Upload Company
                else if (EnumVal == 4)
                    entity.UploadOperation = UploadOperationEnum.UpdateCompany; //Update Company


                leadList.Add(entity);

                rowNo++;
            }
            if (leadList.Count > 0)
            {
                leadList[leadList.Count - 1].IsLastRecord = true;
            }

            if (EnumVal == 2)
                QueueforUpdate(leadList, HistoryId, true);

            else if (EnumVal == 4)
                QueueforUpdate(leadList, HistoryId, false);

            else
                Queue(leadList, HistoryId);

            return Json(new Tuple<bool, string>(true, InfoJoyResourceFile.MsgProcessing));
        }
        public void Queue(List<ListLeadEntity> listLeads, Guid HistoryId)
        {
            ////var app = BusinessFactory.CreateLeadManagerBL();
            ////var result = app.UpdateUploadHistory(HistoryId, 2);
            ///

            var dict = new Dictionary<string, Guid>();
            dict.Add("HistoryId", HistoryId);
            var jsn = JsonConvert.SerializeObject(dict);
            var cont = new StringContent(jsn, Encoding.UTF8, "application/json");
            HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("UpdateUploadHistory", cont).Result;
            var res3 = response2;
            var result = new Result();
            if (res3.IsSuccessStatusCode)
            {
                var readTask = res3.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<Result>(readTask.Result);
            }

            Task.Run(() =>
            {
                foreach (var item in listLeads)
                {
                    var message = new BrokeredMessage(item);
                    QueueConnector.QueueClient.SendAsync(message);
                }
            });
        }
        public void QueueforUpdate(List<ListLeadEntity> listLeads, Guid HistoryId, bool islead)
        {
            if (islead == true)
            {
                var duplicates = listLeads.Distinct().GroupBy(s => s.Email).SelectMany(grp => grp.Skip(1)).ToList();
                var Leads = listLeads.GroupBy(x => x.Email).Select(y => y.First()).ToList();
                //var app = BusinessFactory.CreateLeadManagerBL();
                //var resultInvalidLead = app.ImportInvalidContact(duplicates);
                if (duplicates.Count != 0)
                {
                    var json = JsonConvert.SerializeObject(duplicates);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ImportInvalidContact", content).Result;
                    var resp = response;

                    var resultInvalidLead = new LeadImportResult();
                    if (resp.IsSuccessStatusCode)
                    {
                        var readTask = resp.Content.ReadAsStringAsync();
                        resultInvalidLead = JsonConvert.DeserializeObject<LeadImportResult>(readTask.Result);
                    }
                }
                //var result = app.UpdateUploadHistory(HistoryId, 2);

                var dict = new Dictionary<string, Guid>();
                dict.Add("HistoryId", HistoryId);
                var jsn = JsonConvert.SerializeObject(dict);
                var cont = new StringContent(jsn, Encoding.UTF8, "application/json");
                HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("UpdateUploadHistory", cont).Result;
                var res3 = response2;
                var result = new Result();
                if (res3.IsSuccessStatusCode)
                {
                    var readTask = res3.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<Result>(readTask.Result);
                }
                Task.Run(() =>
                {
                    foreach (var item in Leads)
                    {
                        var message = new BrokeredMessage(item);
                        QueueConnector.QueueClient.SendAsync(message);
                    }
                });

            }
            else
            {

                var dict = new Dictionary<string, Guid>();
                dict.Add("HistoryId", HistoryId);
                var jsn = JsonConvert.SerializeObject(dict);
                var cont = new StringContent(jsn, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateUploadHistory", cont).Result;
                var res = response;
                var result = new Result();
                if (res.IsSuccessStatusCode)
                {
                    var readTask = res.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<Result>(readTask.Result);
                }
                Task.Run(() =>
                {
                    foreach (var item in listLeads)
                    {
                        var message = new BrokeredMessage(item);
                        QueueConnector.QueueClient.SendAsync(message);
                    }
                });
            }
        }

        [HttpPost]
        public ActionResult GetFileStatus()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserId", UserID);
            var model = new StatusModel();
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetUploadFileStatus", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<StatusModel>(readTask.Result);
            }
            return Json(model);
        }
        private bool RowColumnMapping(ListLeadEntity entity, string header_name, string colValue, int rowNo)
        {
            if (Enum.IsDefined(typeof(EnumLeadImportField), header_name))
            {
                entity.GetType().GetProperty(header_name).SetValue(entity, colValue);
                return true;
            }
            return false;
        }

        public FileContentResult Downloadsample(bool iscompany)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("iscompany", iscompany.ToString());

            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("Downloadsample", content).Result;
            var res = response;

            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                return File(new System.Text.UTF8Encoding().GetBytes(readTask.Result), "text/csv", "Sample.csv");
            }
            return File(new System.Text.UTF8Encoding().GetBytes(""), "text/csv", "Sample.csv");
        }
    }
}
