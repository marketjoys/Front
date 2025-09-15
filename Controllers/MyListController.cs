using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;
using System.Net.Http;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json.Linq;
using InfoJoy.Data;
using InfoJoy.CommonUtility;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    [SessionTimeOut]
    [TenantRole]

    public class MyListController : Controller
    {
        // GET: MyList
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ListView()
        {
            var UserID = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ListView", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                MyListViewModel data = JsonConvert.DeserializeObject<MyListViewModel>(readTask.Result);
                return View(data);
            }
            else
            {
                return Json("Error");
            }
        }
        public ActionResult AddSingleRecords(string RecordsID, UserListModel ListModel)
        {
            //var UserID = Session["UserId"].ToString();
            //ListModel.CreatedBy = UserID;
            //var listJson = JsonConvert.SerializeObject(ListModel);
            //var dict = new Dictionary<string, string>();
            //dict.Add("RecordsID", RecordsID);
            //dict.Add("ListJson", listJson);

            ListRecordModel model = new ListRecordModel();
            model.recordid = RecordsID;
            model.listdetails.IsLeadList = ListModel.IsLeadList;
            model.listdetails.CreatedBy = ListModel.CreatedBy;
            model.listdetails.ListCount = ListModel.ListCount;
            model.listdetails.ListId = ListModel.ListId;
            model.listdetails.ListName = ListModel.ListName;
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddSingleRecords", content).Result;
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
        public ActionResult GetLeadListRecords(string LeadListId)
        {
            if (LeadListId == "null")
            {
                return null;
            }
            else
            {
                Session.Remove("Listuncheck");
                Session.Remove("ListCheckedIds");

                var UserID = Session["UserId"].ToString();
                var dict = new Dictionary<string, string>();
                dict.Add("UserID", UserID);

                var jsn = JsonConvert.SerializeObject(dict);
                var cont = new StringContent(jsn, Encoding.UTF8, "application/json");
                HttpResponseMessage Resp = GlobalVariable.webapiclient.PostAsync("GetSuppressionListByUserId", cont).Result;



                var read = Resp.Content.ReadAsStringAsync();
                List<SuppressionListEntity> res = JsonConvert.DeserializeObject<List<SuppressionListEntity>>(read.Result);
                MyListPaginationModel model = new MyListPaginationModel();
                model.listid = LeadListId;
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetLeadListRecords", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    Session.Remove("ListPageNumber");
                    Session.Remove("ListRowsPerPage");

                    Session.Remove("LeadListId");
                    Session["LeadListId"] = LeadListId;
                    var readTask = result.Content.ReadAsStringAsync();
                    MyListViewModel data = JsonConvert.DeserializeObject<MyListViewModel>(readTask.Result);
                    data.SuppListWithCount = res;
                    Session["ListLeadCount"] = data.ListCount;

                    return PartialView("_ContactListView", data);
                }
                else
                {
                    return ViewBag("Error");
                }
            }
        }

        public ActionResult ListLeadPagination(string ButtonType, int RowsPerPage, string IsChecked)
        {
            Guid LeadListId = Guid.Parse(Session["LeadListId"].ToString());
            if (ButtonType == "ListOnPageRecords")
            {
                Session.Remove("ListPageNumber");
            }
            int PageNumber = Convert.ToInt32(Session["ListPageNumber"]);
            int UpdatePageNumber = Convert.ToInt32(Session["ListUpdatePageNumber"]);
            if (UpdatePageNumber != 0) { PageNumber = UpdatePageNumber; }

            if (ButtonType == "Next")
            {

                if (PageNumber == 0)
                {
                    PageNumber = (PageNumber + 1) + 1;
                }
                else
                {
                    PageNumber = PageNumber + 1;
                }

                Session["ListPageNumber"] = PageNumber;
            }
            else if (ButtonType == "Previous")
            {
                PageNumber = PageNumber - 1;
                Session["ListPageNumber"] = PageNumber;
            }
            else
            {
                PageNumber = 1;
            }
            Session["ListPageNumber"] = PageNumber;
            Session["ListButtonType"] = ButtonType;
            Session["ListRowsPerPage"] = RowsPerPage;
            var UncheckedIds = Session["Listuncheck"] as List<string>;
            var checkedIds = Session["ListCheckedIds"] as List<string>;
            //var dict = new Dictionary<string, string>();
            //dict.Add("IsChecked", IsChecked);
            //dict.Add("ButtonType", ButtonType);
            //dict.Add("RowsPerPage", RowsPerPage.ToString());
            //var json = JsonConvert.SerializeObject(dict);
            var userid = Session["UserId"].ToString();
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", userid);
            var jsonobj = JsonConvert.SerializeObject(dict);
            var contentobj = new StringContent(jsonobj, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetSuppressionListByUserId", contentobj).Result;
            var res = resp;
            List<SuppressionListEntity> SuppListWithCount = new List<SuppressionListEntity>();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                SuppListWithCount = JsonConvert.DeserializeObject<List<SuppressionListEntity>>(readTask.Result);

            }
            MyListPaginationModel modeldata = new MyListPaginationModel();
            modeldata.paging.buttontype = ButtonType;
            modeldata.paging.RowsPerPage = RowsPerPage;
            modeldata.paging.PageNumber = PageNumber;
            modeldata.listid = LeadListId.ToString();
            modeldata.uncheckids = UncheckedIds;
            modeldata.checkids = checkedIds;
            var json = JsonConvert.SerializeObject(modeldata);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ListLeadPagination", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                MyListViewModel data = JsonConvert.DeserializeObject<MyListViewModel>(readTask.Result);
                data.SuppListWithCount = SuppListWithCount;
                return PartialView("_ContactListView", data);
            }
            else
            {
                return ViewBag("Error");
            }
        }
        public ActionResult GetCompanyListRecords(string CompanyId)
        {
            if (CompanyId == "null")
            {
                return null;

            }
            else
            {
                MyListPaginationModel modeldata = new MyListPaginationModel();
                Session.Remove("CompanyListId");
                Session["CompanyListId"] = CompanyId;
                int PageNumber = 0; int RowsPerPage = 0;
                int UpdatePageNumber = Convert.ToInt32(Session["AcListUpdateAccPageNum"]);
                if (UpdatePageNumber != 0)
                {
                    PageNumber = UpdatePageNumber; RowsPerPage = 10;
                }
                else
                {
                    PageNumber = 1; RowsPerPage = 10;
                }

                var UserID = Session["UserId"].ToString();
                modeldata.listid = CompanyId;
                modeldata.paging.PageNumber = PageNumber;
                modeldata.paging.RowsPerPage = RowsPerPage;
                //var dict = new Dictionary<string, Guid>();
                //dict.Add("CompanyId", Guid.Parse(CompanyId));

                var json = JsonConvert.SerializeObject(modeldata);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var dict = new Dictionary<string, string>();
                dict.Add("UserID", UserID);
                var jsonobj = JsonConvert.SerializeObject(dict);
                var contentobj = new StringContent(jsonobj, Encoding.UTF8, "application/json");
                HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetSuppressionListByUserId", contentobj).Result;
                var res = resp;
                List<SuppressionListEntity> SuppListWithCount = new List<SuppressionListEntity>();
                if (res.IsSuccessStatusCode)
                {
                    var readTask = res.Content.ReadAsStringAsync();
                    SuppListWithCount = JsonConvert.DeserializeObject<List<SuppressionListEntity>>(readTask.Result);

                }
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetCompanyListRecords", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    Session.Remove("AcListPageNumber"); Session.Remove("AcListRowsPerPage");
                    Session.Remove("AccountListUncheck"); Session.Remove("AccountListCheckedIds");
                    var readTask = result.Content.ReadAsStringAsync();
                    MyListViewModel data = JsonConvert.DeserializeObject<MyListViewModel>(readTask.Result);
                    data.SuppListWithCount = SuppListWithCount;
                    return PartialView("_AccountListView", data);
                }
                else
                {
                    return ViewBag("Error");
                }
            }

        }
        public ActionResult CompanyListPagination(string ButtonType, int RowsPerPage, string IsChecked)
        {
            Guid CompanyId = Guid.Parse(Session["CompanyListId"].ToString());
            MyListPaginationModel modedata = new MyListPaginationModel();
            if (ButtonType == "OnPageRecords")
            {
                Session.Remove("AcListPageNumber");
            }
            int PageNumber = Convert.ToInt32(Session["AcListPageNumber"]);
            int UpdatePageNumber = Convert.ToInt32(Session["AcListUpdateAccPageNum"]);
            if (UpdatePageNumber != 0) { PageNumber = UpdatePageNumber; }

            if (ButtonType == "Next")
            {

                if (PageNumber == 0)
                {
                    PageNumber = (PageNumber + 1) + 1;
                }
                else
                {
                    PageNumber = PageNumber + 1;
                }

                Session["AcListPageNumber"] = PageNumber;
            }
            else if (ButtonType == "Previous")
            {
                PageNumber = PageNumber - 1;
                Session["AcListPageNumber"] = PageNumber;
            }
            else
            {
                PageNumber = 1;
            }
            var UserID = Session["UserId"].ToString();
            //var dict = new Dictionary<string, string>();
            //dict.Add("IsChecked", IsChecked);
            //dict.Add("ButtonType", ButtonType);
            //dict.Add("RowsPerPage", RowsPerPage.ToString());
            //var json = JsonConvert.SerializeObject(dict);
            var UncheckedIds = Session["AccountListUncheck"] as List<string>;
            var checkedIds = Session["AccountListCheckedIds"] as List<string>;
            modedata.listid = CompanyId.ToString();
            modedata.paging.PageNumber = PageNumber;
            modedata.paging.RowsPerPage = RowsPerPage;
            modedata.uncheckids = UncheckedIds;
            modedata.checkids = checkedIds;
            var json = JsonConvert.SerializeObject(modedata);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID);
            var jsonobj = JsonConvert.SerializeObject(dict);
            var contentobj = new StringContent(jsonobj, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("GetSuppressionListByUserId", contentobj).Result;
            var res = resp;
            List<SuppressionListEntity> SuppListWithCount = new List<SuppressionListEntity>();
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                SuppListWithCount = JsonConvert.DeserializeObject<List<SuppressionListEntity>>(readTask.Result);

            }
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("CompanyListPagination", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                Session.Remove("AcListUpdateAccPageNum");
                var readTask = result.Content.ReadAsStringAsync();
                MyListViewModel data = JsonConvert.DeserializeObject<MyListViewModel>(readTask.Result);
                Session["AcListSearchCount"] = data.ListCount;
                data.IsChecked = Convert.ToBoolean(IsChecked);
                data.SuppListWithCount = SuppListWithCount;
                return PartialView("_AccountListView", data);
            }
            else
            {
                return ViewBag("Error");
            }
        }

        public ActionResult DeleteList(UserListModel model)
        {
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteList", content).Result;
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

        public ActionResult DeleteListRecords(string RecordsID, UserListModel ListDetail)
        {
            DeleteListRecordsModel data = new DeleteListRecordsModel();
            var UserID = Session["UserId"].ToString();
            ListDetail.CreatedBy = UserID;
            var listJson = JsonConvert.SerializeObject(ListDetail);
            //var dict = new Dictionary<string, string>();
            //dict.Add("RecordsID", RecordsID);
            //dict.Add("ListDetails", listJson);
            data.RecordsID = RecordsID;
            data.userlist.IsLeadList = ListDetail.IsLeadList;
            data.userlist.ListCount = ListDetail.ListCount;
            data.userlist.ListId = ListDetail.ListId;
            data.userlist.ListName = ListDetail.ListName;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteListRecords", content).Result;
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
        public ActionResult DeleteContactListRecordsBulk(Guid LeadListID)
        {
            var Emails = Session["Listuncheck"] as List<string>;
            //var dict = new Dictionary<string, Guid>();
            //dict.Add("LeadListID", LeadListID);      
            //var json = JsonConvert.SerializeObject(dict);

            DeleteListRecordsModel data = new DeleteListRecordsModel();
            data.userlist.ListId = LeadListID;
            data.listcheckids = Emails;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteContactListRecordsBulk", content).Result;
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
        public ActionResult DeleteAccountListRecordsBulk(Guid CompanyListID)
        {
            var Domains = Session["AccountListUncheck"] as List<string>;
            DeleteListRecordsModel data = new DeleteListRecordsModel();
            data.listcheckids = Domains;
            data.userlist.ListId = CompanyListID;
            //var dict = new Dictionary<string, Guid>();
            //dict.Add("CompanyListID", CompanyListID);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteAccountListRecordsBulk", content).Result;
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
        public ActionResult DeleteContactListRecords(Guid LeadListID)
        {
            var Emails = Session["ListCheckedIds"] as List<string>;
            //var dict = new Dictionary<string, Guid>();
            //dict.Add("LeadListID", LeadListID);
            DeleteListRecordsModel data = new DeleteListRecordsModel();
            data.listcheckids = Emails;
            data.userlist.ListId = LeadListID;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteContactListRecords", content).Result;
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
        public ActionResult DeleteAccountListRecords(Guid CompanyListID)
        {
            var Domains = Session["AccountListCheckedIds"] as List<string>;
            DeleteListRecordsModel data = new DeleteListRecordsModel();
            data.listcheckids = Domains;
            data.userlist.ListId = CompanyListID;
            //var dict = new Dictionary<string, Guid>();
            //dict.Add("CompanyListID", CompanyListID);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteAccountListRecords", content).Result;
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
        //public ActionResult RecordsHandling(bool IsSelectAll, bool IsChecked, string Email)
        //{
        //    var dict = new Dictionary<string, string>();
        //    dict.Add("IsSelectAll", IsSelectAll.ToString());
        //    dict.Add("IsChecked", IsChecked.ToString());
        //    dict.Add("Email", Email);
        //    var Data = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Data, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MyListApi/RecordsHandling", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {

        //        return null;

        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");

        //    }

        //}
        public ActionResult RecordsHandling(bool IsSelectAll, bool IsChecked, string Email)
        {
            var uncheckedIds = new List<string>();
            var checkedIds = new List<string>();

            var LPuncheckedIds = new List<string>();
            var LPcheckedIds = new List<string>();


            var sessionIds = Session["Listuncheck"] as List<string>;
            var SessionCheckedIds = Session["ListCheckedIds"] as List<string>;

            if (IsSelectAll && !IsChecked)
            {
                uncheckedIds.Add(Email);
                if (sessionIds == null)
                {
                    sessionIds = uncheckedIds;
                }
                else
                {
                    sessionIds = uncheckedIds.Concat(sessionIds).ToList();
                }

                Session["Listuncheck"] = sessionIds;
            }
            else if (IsSelectAll && IsChecked)
            {
                sessionIds.Remove(Email);
                Session["Listuncheck"] = sessionIds;
            }

            else if (!IsSelectAll && IsChecked)
            {
                checkedIds.Add(Email);
                if (SessionCheckedIds == null)
                {
                    SessionCheckedIds = checkedIds;
                }
                else
                {
                    SessionCheckedIds = checkedIds.Concat(SessionCheckedIds).ToList();
                }

                Session["ListCheckedIds"] = SessionCheckedIds;
            }
            else if (!IsSelectAll && !IsChecked)
            {
                SessionCheckedIds.Remove(Email);
                Session["ListCheckedIds"] = SessionCheckedIds;

            }
            return null;
        }
        //public ActionResult AccRecordsHandling(bool IsSelectAll, bool IsChecked, string CompanyUrl)
        //{
        //    var dict = new Dictionary<string, string>();
        //    dict.Add("IsSelectAll", IsSelectAll.ToString());
        //    dict.Add("IsChecked", IsChecked.ToString());
        //    dict.Add("CompanyUrl", CompanyUrl);
        //    var Data = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Data, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MyListApi/AccRecordsHandling", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {

        //        return null;

        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");

        //    }

        //}

        public ActionResult AccRecordsHandling(bool IsSelectAll, bool IsChecked, string CompanyUrl)
        {
            //Session.Remove("CheckedIds");
            var uncheckedIds = new List<string>();
            var checkedIds = new List<string>();

            var sessionIds = Session["AccountListUncheck"] as List<string>;
            var SessionCheckedIds = Session["AccountListCheckedIds"] as List<string>;


            if (IsSelectAll && !IsChecked)
            {
                uncheckedIds.Add(CompanyUrl);
                if (sessionIds == null)
                {
                    sessionIds = uncheckedIds;
                }
                else
                {
                    sessionIds = uncheckedIds.Concat(sessionIds).ToList();
                }

                Session["AccountListUncheck"] = sessionIds;
            }
            else if (IsSelectAll && IsChecked)
            {
                sessionIds.Remove(CompanyUrl);
                Session["AccountListUncheck"] = sessionIds;
            }

            else if (!IsSelectAll && IsChecked)
            {
                checkedIds.Add(CompanyUrl);
                if (SessionCheckedIds == null)
                {
                    SessionCheckedIds = checkedIds;
                }
                else
                {
                    SessionCheckedIds = checkedIds.Concat(SessionCheckedIds).ToList();
                }

                Session["AccountListCheckedIds"] = SessionCheckedIds;
            }
            else if (!IsSelectAll && !IsChecked)
            {
                SessionCheckedIds.Remove(CompanyUrl);
                Session["AccountListCheckedIds"] = SessionCheckedIds;

            }

            return null;
        }
        public ActionResult AddEmailSuppressionBulk(/*string LeadListID, */string EmailSuppressionListID)
        {
            SuppressionAndMyListModel data = new SuppressionAndMyListModel();
            var Emails = Session["Listuncheck"] as List<string>;
            var LeadListId = Session["LeadListId"].ToString();
            //var dict = new Dictionary<string, string>();
            //dict.Add("LeadListID", LeadListID);
            //dict.Add("EmailSuppressionListID", EmailSuppressionListID);
            data.emailordomain = Emails;
            data.listid = LeadListId;
            data.suppressionid = EmailSuppressionListID;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddEmailSuppressionBulk", content).Result;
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
        public ActionResult AddEmailSuppression(/*string LeadListID, */string EmailSuppressionListID)
        {
            //var dict = new Dictionary<string, string>();
            SuppressionAndMyListModel data = new SuppressionAndMyListModel();
            ////dict.Add("LeadListID", LeadListID);
            //dict.Add("EmailSuppressionListID", EmailSuppressionListID);
            var LeadListId = Session["LeadListId"].ToString();
            var Emails = Session["ListCheckedIds"] as List<string>;
            data.suppressionid = EmailSuppressionListID;
            data.listid = LeadListId;
            data.emailordomain = Emails;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddEmailSuppression", content).Result;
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
        public ActionResult AddDomainSuppressionBulk(/*string LeadListID, */string DomainSuppressionListID)
        {
            SuppressionAndMyListModel data = new SuppressionAndMyListModel();
            var CompanyListId = Session["CompanyListId"].ToString();
            var Domains = Session["AccountListUncheck"] as List<string>;
            data.suppressionid = DomainSuppressionListID;
            data.emailordomain = Domains;
            data.listid = CompanyListId;
            //var dict = new Dictionary<string, string>();
            ////dict.Add("LeadListID", LeadListID);
            //dict.Add("DomainSuppressionListID", DomainSuppressionListID);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddDomainSuppressionBulk", content).Result;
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
        public ActionResult AddDomainSuppression(/*string LeadListID, */string DomainSuppressionListID)
        {
            SuppressionAndMyListModel data = new SuppressionAndMyListModel();
            var CompanyListId = Session["CompanyListId"].ToString();
            var Domains = Session["AccountListCheckedIds"] as List<string>;
            //var dict = new Dictionary<string, string>();
            ////dict.Add("LeadListID", LeadListID);
            //dict.Add("DomainSuppressionListID", DomainSuppressionListID);
            data.listid = CompanyListId;
            data.suppressionid = DomainSuppressionListID;
            data.emailordomain = Domains;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddDomainSuppression", content).Result;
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
        public ActionResult DownloadContactList(Guid LeadListID, string ListName)
        {
            var UserID = Session["UserId"].ToString();

            var model = Session["UserContext"] as UserDetails;
            DownloadMyListModel data = new DownloadMyListModel();
            data.ListName = ListName;
            data.CreatedBy = Guid.Parse(UserID);
            data.ListID = LeadListID;
            data.usercontext = model;

            //var dict = new Dictionary<string, string>();
            //dict.Add("LeadListID", LeadListID.ToString());
            //dict.Add("CreatedBy",UserID);
            //dict.Add("ListName", ListName);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadContactList", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                return Json(InfoJoyResourceFile.MsgProcessing);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult DownloadAccountList(Guid CompanyListID, string ListName)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            DownloadMyListModel data = new DownloadMyListModel();
            data.usercontext = UserContext;
            data.ListID = CompanyListID;
            data.ListName = ListName;
            data.CreatedBy = UserContext.UserId;
            // var UserID = Session["UserId"].ToString();
            //var dict = new Dictionary<string, string>();
            //dict.Add("CompanyListID", CompanyListID.ToString());
            // dict.Add("CreatedBy",UserID);
            //dict.Add("ListName", ListName);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadAccountList", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                return Json(InfoJoyResourceFile.MsgProcessing);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        //public ActionResult GetCountForDelete(bool IsContact)
        //{
        //    var dict = new Dictionary<string, bool>();
        //    dict.Add("IsContact", IsContact);
        //    var Jsonstr = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MyListApi/GetCountForDelete", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {
        //        var readTask = result.Content.ReadAsStringAsync();
        //        var returnJson = readTask.Result;
        //        return Json(returnJson);

        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");
        //    }

        //}
        public ActionResult GetCountForDelete(bool IsContact)
        {
            int count = 0;
            if (IsContact)
            {
                var SessionCheckedIds = Session["ListCheckedIds"] as List<string>;
                if (SessionCheckedIds != null)
                {
                    count = SessionCheckedIds.Count();

                }
            }
            else
            {
                var SessionCheckedIds = Session["AccountListCheckedIds"] as List<string>;
                if (SessionCheckedIds != null)
                {
                    count = SessionCheckedIds.Count();

                }

            }
            return Json(count);

        }
    }
}