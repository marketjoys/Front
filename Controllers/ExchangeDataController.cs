using Architecture.Foundation.DataValidator;
using InfoJoy.CommonUtility;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using LumenWorks.Framework.IO.Csv;
using Microsoft.ServiceBus.Messaging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    public class ExchangeDataController : Controller
    {
        // GET: ExchangeData
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult UserExchangeData()
        {
            var Role = Session["UserRole"].ToString();
            if (Role.Equals("SuperAdmin"))
            {
                return RedirectToAction("AccessDenied", "Error");
            }
            else
            {
                var UserID = Session["UserId"].ToString();
                var dict = new Dictionary<string, string>();
                dict.Add("UserId", UserID);
                var model = new List<ExchangeFileDetailsModel>();
                var json = JsonConvert.SerializeObject(dict);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetAllExchangeFileStatus", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    model = JsonConvert.DeserializeObject<List<ExchangeFileDetailsModel>>(readTask.Result);
                }
                var details = new UploadFileModel();
                details.exchangefile = model;
                return View(details);
            }
        }

        [HttpGet]
        public ActionResult GetFileStatus()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserId", UserID);
            var model = new ExchangeFileDetailsModel();
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetFileStatus", content).Result;
            var result = response;

            if (response.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<ExchangeFileDetailsModel>(readTask.Result);
            }
            return Json(model);
        }
        [HttpPost]
        public ActionResult UserExchangeData(HttpPostedFileBase files)
        {
            if (files != null)
            {
                if (ModelState.IsValid)
                {
                    if (files != null && files.ContentLength > 0)
                    {
                        if (files.FileName.EndsWith(".csv"))
                        {
                            var UserID = Session["UserId"].ToString();
                            var dict1 = new Dictionary<string, string>();
                            dict1.Add("UserId", UserID);
                            var obj = new List<ExchangeFileDetailsModel>();
                            var json1 = JsonConvert.SerializeObject(dict1);
                            var content1 = new StringContent(json1, Encoding.UTF8, "application/json");
                            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetAllExchangeFileStatus", content1).Result;
                            var result = resp;
                            if (result.IsSuccessStatusCode)
                            {
                                var readTask = result.Content.ReadAsStringAsync();
                                obj = JsonConvert.DeserializeObject<List<ExchangeFileDetailsModel>>(readTask.Result);
                            }

                            Session["ExchangeFileName"] = files.FileName;
                            Session["ExchangeFileSize"] = files.ContentLength;
                            Dictionary<string, string> dict = new Dictionary<string, string>();
                            dict.Add("EnumVal", "1");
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
                            var stream = files.InputStream;
                            var csvTable = new DataTable();
                            using (var csvReader =
                            new CsvReader(new StreamReader(stream), true))
                            {
                                csvTable.Load(csvReader);
                                csvTable = csvTable.Rows.Cast<DataRow>().Where(row => !row.ItemArray.All(field => field is System.DBNull || string.Compare((field as string).Trim(), string.Empty) == 0)).CopyToDataTable();
                                Session["ExchangeTable"] = csvTable;
                            }
                            var AllowedRecords = ConfigurationManager.AppSettings["AllowedRecords"];
                            if (csvTable.Rows.Count > Int32.Parse(AllowedRecords))
                            {
                                string message = string.Format(InfoJoyResourceFile.MsgMaxRecordsCsv);
                                ModelState.AddModelError(string.Empty, message);
                            }
                            else
                            {
                                var model = new UploadFileModel();
                                model.dt = csvTable.Rows.Cast<System.Data.DataRow>().Take(10).CopyToDataTable();
                                model.LeadLists = new Dictionary<Guid, string>();
                                foreach (var items in Header)
                                {
                                    model.Headerslist.Add(items.LeadField.ToString(), items.LeadField.ToString());
                                }
                                model.exchangefile = obj;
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
                return View("UserExchangeData");
            }
        }
        [HttpPost]
        public async Task<ActionResult> ImportFile(HeaderList list)
        {
            List<Tuple<int, string, string>> ValidationErrors = new List<Tuple<int, string, string>>();

            var leadsImportTable = new DataTable();
            var usercontext = Session["UserContext"] as UserDetails;
            var userid = usercontext.UserId;

            var file = Session["ExchangeFileName"];
            var FileSize = Session["ExchangeFileSize"].ToString();

            List<ExchangeLeadEntity> leadList = new List<ExchangeLeadEntity>();
            var leadsTable = (DataTable)Session["ExchangeTable"];
            foreach (var item in list.headers)
            {
                if (!leadsImportTable.Columns.Contains(item.header_name))
                {
                    leadsImportTable.Columns.Add(item.header_name);
                }
            }
            var ExchangeDataId = Guid.NewGuid();
            var ExchangeEntity = new ExchangeDataEntity()
            {
                DuplicateCount = 0,
                ValidCount = 0,
                InValidCount = 0,
                ExchangeDataID = ExchangeDataId,
                ExchangeDataName = file.ToString(),
                UploadOnUTC = DateTime.UtcNow,
                RecordCount = leadsTable.Rows.Count,
                FileSize = FileSize,
                TimeZoneId = usercontext.TimeZoneId,
                CreatedBy = userid.ToString()
            };
            int rowNo = 0;

            foreach (DataRow row in leadsTable.Rows)
            {
                ExchangeLeadEntity entity = new ExchangeLeadEntity();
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
                entity.ExchangeDataId = ExchangeDataId;
                entity.ValidateOperation = ValidateOperations.Add;
                entity.ExchangeDataNameTime = ExchangeEntity.ExchangeDataName + ExchangeEntity.UploadOnUTC;
                leadList.Add(entity);
                rowNo++;
            }
            if (leadList.Count > 0)
            {
                leadList[leadList.Count - 1].IsLastRecord = true;
            }


            var jsonVal = JsonConvert.SerializeObject(ExchangeEntity);
            var content2 = new StringContent(jsonVal, Encoding.UTF8, "application/json");
            HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("SetExchangeDataInfo", content2).Result;
            var res2 = response2;
            var result1 = new Result();
            if (res2.IsSuccessStatusCode)
            {
                var readTask = res2.Content.ReadAsStringAsync();
                result1 = JsonConvert.DeserializeObject<Result>(readTask.Result);
            }
            InsertDataIntoQueue(leadList);
            return Json(new Tuple<bool, string>(true, InfoJoyResourceFile.MsgProcessing));
        }
        private void InsertDataIntoQueue(List<ExchangeLeadEntity> listLeads)
        {
            foreach (var item in listLeads)
            {
                var message = new BrokeredMessage(item);
                ExchangeDataQueueConnector.QueueClient.SendAsync(message);
            }
        }
        private bool RowColumnMapping(ExchangeLeadEntity entity, string header_name, string colValue, int rowNo)
        {

            if (Enum.IsDefined(typeof(EnumLeadImportField), header_name))
            {
                entity.GetType().GetProperty(header_name).SetValue(entity, colValue);
                return true;
            }
            return false;

        }
    }
}