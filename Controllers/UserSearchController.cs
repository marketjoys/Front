using InfoJoy.BusinessLayer;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    public class UserSearchController : Controller
    {
        // GET: UserSearch
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult UserSearchView()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            var SearchId = Request.QueryString[""] ?? string.Empty;
            MySearchModel data = new MySearchModel();
            data.UserId = UserID.ToString();
            data.SearchID = SearchId;



            //var dict = new Dictionary<string, string>();
            //dict.Add("UserID", UserID.ToString());
            //dict.Add("SearchId", SearchId);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");



            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID.ToString());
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
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserSearchView", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel respdata = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                respdata.SuppListWithCount = SuppListWithCount;
                return View(respdata);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult AccountUserSearchView()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            var SearchId = Request.QueryString[""] ?? string.Empty;
            //var dict = new Dictionary<string, string>();
            //dict.Add("UserID", UserID.ToString());
            //dict.Add("SearchId", SearchId);
            MySearchModel data = new MySearchModel();
            data.UserId = UserID.ToString();
            data.SearchID = SearchId;
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID.ToString());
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
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserSearchView_Account", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel respdata = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                respdata.SuppListWithCount = SuppListWithCount;
                return View(respdata);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }

        public ActionResult UnmaskContact(string leadid)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            //var dictionary = new Dictionary<string, string>();
            //dictionary.Add("TenantID", UserContext.TenantId.ToString());
            //var tenantid = UserContext.TenantId.ToString();
            var Jsonobj = JsonConvert.SerializeObject(UserContext);
            var content = new StringContent(Jsonobj, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", content).Result;

            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                int credit = JsonConvert.DeserializeObject<int>(readTask.Result);
                if (credit >= 1)
                {
                    MaskingModel data = new MaskingModel();
                    data.leadid = leadid;
                    data.tenantid = UserContext.TenantId.ToString();
                    //var dict = new Dictionary<string, string>();
                    //dict.Add("leadid", leadid);
                    //dict.Add("tenantid", UserContext.TenantId.ToString());
                    var json = JsonConvert.SerializeObject(data);
                    var stringcontent = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UnmaskContact", stringcontent).Result;
                    if (resp.IsSuccessStatusCode)
                    {
                        Session["AvailableCredit"] = UserContext.AvailableCredit - 1;
                        UserContext.AvailableCredit = UserContext.AvailableCredit - 1;
                        Session["UserContext"] = UserContext;
                        var readdata = resp.Content.ReadAsStringAsync();
                        UnmaskDataModel respdata = JsonConvert.DeserializeObject<UnmaskDataModel>(readdata.Result);
                        respdata.AvailableCredit = UserContext.AvailableCredit;
                        return Json(respdata, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return RedirectToAction("Error", "Error");
                    }
                }
                else
                    return Json("Insufficient credit");
            }
            return RedirectToAction("Error", "Error");


        }

        public ActionResult BindSearchFilters(string search, string FieldType)
        {
            BindFilters data = new BindFilters();
            data.FieldType = FieldType;
            data.search = search;
            //var dict = new Dictionary<string, string>();
            //dict.Add("search", search);
            //dict.Add("FieldType", FieldType);
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("BindSearchFilters", content).Result;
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
        public ActionResult BindSearchFiltersDepedent(BindFilters val)
        {

            var json = JsonConvert.SerializeObject(val);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("BindSearchFiltersDepedent", content).Result;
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
        public ActionResult GetContactsSearchResult(UserSearchModel model)
        {
            UserContactSearchParamAndPagingModel modeldata = new UserContactSearchParamAndPagingModel();
            modeldata.usersearch = model;
            modeldata.userdata = Session["UserContext"] as UserDetails;
            //modeldata.paging.PageNumber = Convert.ToInt32(Session["PageNumber"]);
            //modeldata.paging.RowsPerPage = Convert.ToInt32(Session["RowsPerPage"]);
            //modeldata.paging.UpdatePageNumber = Convert.ToInt32(Session["UpdatePageNumber"]);
            //modeldata.paging.UpdateRows = Convert.ToInt32(Session["UpdateRows"]);

            var Data = JsonConvert.SerializeObject(modeldata);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetContactSearchClient", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                Session.Remove("PageNumber");
                Session.Remove("RowsPerPage");

                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel data = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                data.currentpagesize = data.headers.Count();
                Session["ContactsSearch"] = data.headers;
                Session["SearchParameters"] = data.contactsearchparam;
                Session["Contacts_sorting"] = data.headers;

                Session.Remove("uncheck");
                Session.Remove("CheckedIds");
                Session["ContactSearchCount"] = data.SearchCount;


                if (data.headers.Count == 0)
                {
                    return PartialView("_NoRecordsFound", data);

                }
                else
                {
                    return PartialView("_UserContactView", data);

                }
            }
            else
            {
                return Json("Error Partial");

            }
        }
        public ActionResult GetAccountsSearchResult(UserSearchModel model)
        {
            UserContactSearchParamAndPagingModel modeldata = new UserContactSearchParamAndPagingModel();
            int UpdatePageNumber = Convert.ToInt32(Session["UpdateAccPageNum"]);
            var UserContext = Session["UserContext"] as UserDetails;
            modeldata.usersearch = model;
            //modeldata.paging.UpdatePageNumber = UpdatePageNumber;
            modeldata.userdata = UserContext;

            var Data = JsonConvert.SerializeObject(modeldata);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetAccountsSearchClient", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel data = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                data.currentpagesize = data.headers.Count();
                Session.Remove("AccountUncheck");
                Session.Remove("AccountCheckedIds");
                Session["AccountSearchCount"] = data.SearchCount;
                Session["AccountsSearch"] = data.headers;
                Session.Remove("PageNumber");
                Session.Remove("RowsPerPage");
                Session["AccSearchParameters"] = data.accountparam;


                if (data.headers.Count == 0)
                {
                    return PartialView("_NoRecordsFound", data);

                }
                else
                {
                    return PartialView("_UserAccountView", data);

                }
            }
            else
            {
                return Json("Error Partial");

            }

        }
        public ActionResult Pagination(string ButtonType, int RowsPerPage, string IsChecked, ListRecordsModel UncheckedIds, string SortColumn, string SortType)
        {
            //var jsonIds = JsonConvert.SerializeObject(UncheckedIds);
            var SearchParameters = Session["SearchParameters"] as ContactSearchParamEntity;
            if (SortType != null && SortColumn != null && ButtonType == "")
            {
                Session.Remove("PageNumber");
                Session.Remove("UpdatePageNumber");
            }
            int PageNumber = Convert.ToInt32(Session["PageNumber"]);
            //int UpdatePageNumber = Convert.ToInt32(Session["UpdatePageNumber"]);
            //string pageno;
            //if (Session["PageNumber"] != null)
            //    pageno = Session["PageNumber"].ToString();
            //else
            //    pageno = "1";

            //string UpdatePageNo;
            //if (Session["UpdatePageNumber"] != null)
            //    UpdatePageNo = Session["PageNumber"].ToString();
            //else
            //    UpdatePageNo = "1";
            switch (ButtonType)
            {
                case "Next":
                    PageNumber = PageNumber == 0 ? PageNumber + 2 : PageNumber + 1;
                    break;

                case "Previous":
                    PageNumber = PageNumber == 1 ? PageNumber : PageNumber - 1;
                    break;

                case "OnPageRecords":
                    Session.Remove("PageNumber");
                    PageNumber = 1;
                    break;

                default:
                    PageNumber = 1;
                    break;
            }


            //if (ButtonType == "OnPageRecords")
            //{
            //    Session.Remove("PageNumber");

            //}


            //int PageNumber = Convert.ToInt32(string.IsNullOrEmpty(pageno.ToString())? "0":pageno);
            //int UpdatePageNumber = Convert.ToInt32(string.IsNullOrEmpty(UpdatePageNo.ToString()) ? "0" : UpdatePageNo);

            Session["PageNumber"] = PageNumber;
            //Session["ButtonType"] = ButtonType;
            //Session["RowsPerPage"] = RowsPerPage;

            PaginationModel model = new PaginationModel();
            model.SortColumn = string.IsNullOrEmpty(SortColumn) ? "Email" : SortColumn;
            model.SortType = string.IsNullOrEmpty(SortType) ? "Asc" : SortType;
            model.ButtonType = ButtonType;
            model.RowsPerPage = RowsPerPage;
            model.IsChecked = IsChecked;
            model.AdminCheckedIds = Session["CheckedIds"] as List<Guid>;
            model.Adminuncheck = Session["uncheck"] as List<Guid>;
            model.PageNumber = PageNumber;
            //model.UpdatePageNumber = UpdatePageNumber;
            model.contactsearchparam = SearchParameters;

            var Data = JsonConvert.SerializeObject(model);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("PaginationClient", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel data = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                data.currentpagesize = data.headers.Count();
                return PartialView("_UserContactView", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }

        }

        //public ActionResult RecordsHandling(bool IsSelectAll, bool IsChecked, string LeadProfileId)
        //{
        //    // var CheckedJson = JsonConvert.SerializeObject(CheckedIDs);
        //    var dict = new Dictionary<string, string>();
        //    dict.Add("IsSelectAll", IsSelectAll.ToString());
        //    dict.Add("IsChecked", IsChecked.ToString());
        //    dict.Add("LeadProfileId", LeadProfileId);
        //    var Data = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Data, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserSearchApi/RecordsHandling", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {
        //        var readTask = result.Content.ReadAsStringAsync();
        //        return Json(readTask.Result, JsonRequestBehavior.AllowGet);

        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");

        //    }

        //}
        //public ActionResult AccRecordsHandling(bool IsSelectAll, bool IsChecked, string CompanyId)
        //{
        //    // var CheckedJson = JsonConvert.SerializeObject(CheckedIDs);
        //    var dict = new Dictionary<string, string>();
        //    dict.Add("IsSelectAll", IsSelectAll.ToString());
        //    dict.Add("IsChecked", IsChecked.ToString());
        //    dict.Add("CompanyId", CompanyId);
        //    var Data = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Data, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserSearchApi/AccRecordsHandling", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {
        //        var readTask = result.Content.ReadAsStringAsync();
        //        return Json(readTask.Result, JsonRequestBehavior.AllowGet);

        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");

        //    }

        //}


        public ActionResult AccountPagination(string ButtonType, int RowsPerPage, string IsChecked, string SortColumn, string SortType)
        {
            //var dict = new Dictionary<string, string>();
            //dict.Add("ButtonType", ButtonType); dict.Add("RowsPerPage", RowsPerPage.ToString()); dict.Add("IsChecked", IsChecked);
            //dict.Add("SortColumn", SortColumn); dict.Add("SortType", SortType);
            //string pageno;
            //if (Session["PageNumber"] != null)
            //    pageno = Session["PageNumber"].ToString();
            //else
            //    pageno = "1";

            //string UpdatePageNo;
            //if (Session["UpdateAccPageNum"] != null)
            //    UpdatePageNo = Session["UpdateAccPageNum"].ToString();
            //else
            //    UpdatePageNo = "1";



            //if (ButtonType == "OnPageRecords")
            //{
            //    Session.Remove("PageNumber");

            //}
            int PageNumber = Convert.ToInt32(Session["PageNumber"]);
            int UpdatePageNumber = Convert.ToInt32(Session["UpdateAccPageNum"]);

            switch (ButtonType)
            {
                case "Next":
                    PageNumber = PageNumber == 0 ? PageNumber + 2 : PageNumber + 1;
                    break;

                case "Previous":
                    PageNumber = PageNumber == 1 ? PageNumber : PageNumber - 1;
                    break;

                case "OnPageRecords":
                    Session.Remove("PageNumber");
                    PageNumber = 1;
                    break;

                default:
                    PageNumber = 1;
                    break;
            }
            Session["PageNumber"] = PageNumber;
            //Session["ButtonType"] = ButtonType;
            //Session["RowsPerPage"] = RowsPerPage;

            //int PageNumber = Convert.ToInt32(string.IsNullOrEmpty(pageno.ToString()) ? "0" : pageno);
            //int UpdatePageNumber = Convert.ToInt32(string.IsNullOrEmpty(UpdatePageNo.ToString()) ? "0" : UpdatePageNo);

            var SearchParameters = Session["AccSearchParameters"] as AccountSearchParam;
            PaginationModel model = new PaginationModel();
            model.SortColumn = string.IsNullOrEmpty(SortColumn) ? "CompanyName" : SortColumn;
            model.SortType = string.IsNullOrEmpty(SortType) ? "Asc" : SortType;
            model.ButtonType = ButtonType;
            model.RowsPerPage = RowsPerPage;
            model.IsChecked = IsChecked;
            model.AdminCheckedIds = Session["CheckedIds"] as List<Guid>;
            model.Adminuncheck = Session["uncheck"] as List<Guid>;
            model.PageNumber = PageNumber;
            //model.UpdatePageNumber = UpdatePageNumber;
            model.accountsearchparam = SearchParameters;
            var Data = JsonConvert.SerializeObject(model);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AccountPaginationClient", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                UserSearchViewModel data = JsonConvert.DeserializeObject<UserSearchViewModel>(readTask.Result);
                data.currentpagesize = data.headers.Count();
                return PartialView("_UserAccountView", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }

        //public ActionResult AddBulkContactRecords(string ListName, string LeadListId)
        //{
        //    var UserContext = Session["UserContext"] as UserDetails;
        //    var UserID = UserContext.UserId;
        //    UserListEntity entity = new UserListEntity();
        //    entity.CreatedBy = UserID.ToString();
        //    entity.ListName = ListName;
        //    entity.ListId = Guid.Parse(LeadListId);
        //    //var ListNameJson = JsonConvert.SerializeObject(ListName);
        //    //var LeadListIdJson = JsonConvert.SerializeObject(LeadListId);

        //    //var dict = new Dictionary<string, string>();
        //    //dict.Add("ListName", ListName);
        //    //dict.Add("LeadListId", LeadListId);
        //    //dict.Add("CreatedBy", UserID.ToString());
        //    var Jsonstr = JsonConvert.SerializeObject(entity);
        //    var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddBulkContactRecords", content).Result;
        //    var result = response;
        //    if (result.IsSuccessStatusCode)
        //    {
        //        var readTask = result.Content.ReadAsStringAsync();
        //        return Json(readTask.Result, JsonRequestBehavior.AllowGet);
        //    }
        //    else
        //    {
        //        return RedirectToAction("Error", "Error");

        //    }
        //}

        public ActionResult InsertRecords(string ListName, string LeadListId)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            var dict = new Dictionary<string, string>();
            var LeadProfileIds = Session["CheckedIds"] as List<Guid>;
            //dict.Add("ListName", ListName);
            //dict.Add("LeadListId", LeadListId);
            //dict.Add("CreatedBy", UserID.ToString());
            //dict.Add("AvailableCredit", UserContext.AvailableCredit.ToString());
            //dict.Add("TenantID", UserContext.TenantId.ToString());
            MyListModel model = new MyListModel();
            model.ListId = LeadListId;
            model.ListName = ListName;
            model.TenantID = UserContext.TenantId.ToString();
            model.CheckedIds = LeadProfileIds;
            model.AvailableCredit = UserContext.AvailableCredit;
            model.CreatedBy = UserID.ToString();
            var Jsonstr = JsonConvert.SerializeObject(model);
            var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("InsertRecords", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {

                var readTask = result.Content.ReadAsStringAsync();
                var returnJson = readTask.Result;
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid == true)
                {
                    var dictionary = new Dictionary<string, Guid>();
                    dictionary.Add("TenantID", UserContext.TenantId);
                    var Json = JsonConvert.SerializeObject(UserContext);
                    var cnt = new StringContent(Json, Encoding.UTF8, "application/json");
                    HttpResponseMessage rsp = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", cnt).Result;
                    var reslt = rsp;
                    if (reslt.IsSuccessStatusCode)
                    {
                        var reaTask = reslt.Content.ReadAsStringAsync();
                        Session["AvailableCredit"] = reaTask.Result;
                    }
                    var value = Convert.ToInt32(Session["AvailableCredit"]);
                    data.Message.Add(value.ToString());
                    returnJson = JsonConvert.SerializeObject(data);
                }
                return Json(returnJson, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }


        public ActionResult InsertAccountRecords(string ListName, string CompanyListId)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;

            var dict = new Dictionary<string, string>();
            //dict.Add("ListName", ListName);
            //dict.Add("CompanyListId", CompanyListId);
            //dict.Add("CreatedBy", UserID.ToString());
            //dict.Add("AvailableCredit", UserContext.AvailableCredit.ToString());
            //dict.Add("TenantID", UserContext.TenantId.ToString());

            var CompanyIds = Session["AccountCheckedIds"] as List<Guid>;
            MyListModel model = new MyListModel();
            model.ListId = CompanyListId;
            model.ListName = ListName;
            model.TenantID = UserContext.TenantId.ToString();
            model.CheckedIds = CompanyIds;
            model.AvailableCredit = UserContext.AvailableCredit;
            model.CreatedBy = UserID.ToString();

            var Jsonstr = JsonConvert.SerializeObject(model);
            var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("InsertAccountRecord", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var returnJson = readTask.Result;
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid == true)
                {
                    var dictionary = new Dictionary<string, Guid>();
                    dictionary.Add("TenantID", UserContext.TenantId);
                    var Json = JsonConvert.SerializeObject(UserContext);
                    var cnt = new StringContent(Json, Encoding.UTF8, "application/json");
                    HttpResponseMessage rsp = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", cnt).Result;
                    var reslt = rsp;
                    if (reslt.IsSuccessStatusCode)
                    {
                        var reaTask = reslt.Content.ReadAsStringAsync();
                        Session["AvailableCredit"] = reaTask.Result;
                    }
                    var value = Convert.ToInt32(Session["AvailableCredit"]);
                    data.Message.Add(value.ToString());
                    returnJson = JsonConvert.SerializeObject(data);
                }
                return Json(returnJson, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }

        public ActionResult InsertBulk(string ListName, string LeadListId, int TotalCount)
        {
            var AvailableCredit = Session["AvailableCredit"];
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            //dict.Add("ListName", ListName);
            //dict.Add("LeadListId", LeadListId);
            //dict.Add("CreatedBy", UserID.ToString());
            //dict.Add("totalcount", TotalCount.ToString());
            //dict.Add("AvailableCredit", AvailableCredit.ToString());
            //dict.Add("TenantID", UserContext.TenantId.ToString());
            var LeadProfileIds = Session["uncheck"] as List<Guid>;
            var SearchParameters = Session["SearchParameters"] as ContactSearchParamEntity;
            MyListModel modeldata = new MyListModel();
            modeldata.ListName = ListName;
            modeldata.ListId = LeadListId;
            modeldata.CreatedBy = UserID.ToString();
            modeldata.AvailableCredit = Int32.Parse(AvailableCredit.ToString());
            modeldata.CheckedIds = LeadProfileIds;
            modeldata.searchparam = SearchParameters;
            modeldata.totalcount = TotalCount;
            modeldata.TenantID = UserContext.TenantId.ToString();

            var Jsonstr = JsonConvert.SerializeObject(modeldata);
            var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("InsertBulk", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var returnJson = readTask.Result;
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (data.IsValid == true)
                {
                    var dictionary = new Dictionary<string, Guid>();
                    dictionary.Add("TenantID", UserContext.TenantId);
                    var Json = JsonConvert.SerializeObject(UserContext);
                    var cnt = new StringContent(Json, Encoding.UTF8, "application/json");
                    HttpResponseMessage rsp = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", cnt).Result;
                    var reslt = rsp;
                    if (reslt.IsSuccessStatusCode)
                    {
                        var reaTask = reslt.Content.ReadAsStringAsync();
                        Session["AvailableCredit"] = reaTask.Result;

                    }
                    var value = Convert.ToInt32(Session["AvailableCredit"]);
                    data.Message.Add(value.ToString());
                    returnJson = JsonConvert.SerializeObject(data);

                }
                return Json(returnJson, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }
        public ActionResult InsertAccountBulk(string ListName, string CompanyListID, int TotalCount)
        {
            var AvailableCredit = Session["AvailableCredit"];
            var UserContext = Session["UserContext"] as UserDetails;
            var CompanyIDs = Session["AccountUncheck"] as List<Guid>;
            var SearchParameters = Session["AccSearchParameters"] as AccountSearchParam;

            var dict = new Dictionary<string, string>();
            //dict.Add("ListName", ListName);
            //dict.Add("CompanyListID", CompanyListID);
            //dict.Add("CreatedBy", UserID.ToString());
            //dict.Add("TenantID", UserContext.TenantId.ToString());
            //dict.Add("TotalCount", TotalCount.ToString());
            //dict.Add("AvailableCredit", AvailableCredit.ToString());
            MyListModel data = new MyListModel();
            data.accountsearchparam = SearchParameters;
            data.UncheckIds = CompanyIDs;
            data.ListId = CompanyListID;
            data.ListName = ListName;
            data.TenantID = UserContext.TenantId.ToString();
            data.AvailableCredit = Int32.Parse(AvailableCredit.ToString());
            data.totalcount = TotalCount;
            data.CreatedBy = UserContext.UserId.ToString();


            var Jsonstr = JsonConvert.SerializeObject(data);
            var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("InsertAccountBulk", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var returnJson = readTask.Result;
                Result respdata = JsonConvert.DeserializeObject<Result>(readTask.Result);
                if (respdata.IsValid == true)
                {
                    var dictionary = new Dictionary<string, string>();
                    dictionary.Add("TenantID", UserContext.TenantId.ToString());
                    var Json = JsonConvert.SerializeObject(UserContext.TenantId.ToString());
                    var cnt = new StringContent(Json, Encoding.UTF8, "application/json");
                    HttpResponseMessage rsp = GlobalVariable.webapiclient.PostAsync("GetAvailableCredit", cnt).Result;
                    var reslt = rsp;
                    if (reslt.IsSuccessStatusCode)
                    {
                        var reaTask = reslt.Content.ReadAsStringAsync();
                        Session["AvailableCredit"] = reaTask.Result;
                    }
                    var value = Convert.ToInt32(Session["AvailableCredit"]);
                    respdata.Message.Add(value.ToString());
                    returnJson = JsonConvert.SerializeObject(respdata);
                }
                return Json(returnJson, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return RedirectToAction("Error", "Error");

            }
        }

        public bool RecordsHandling(bool IsSelectAll, bool IsChecked, string LeadProfileId)
        {

            //Session.Remove("CheckedIds");
            var uncheckedIds = new List<Guid>();
            var checkedIds = new List<Guid>();

            var sessionIds = Session["uncheck"] as List<Guid>;
            var SessionCheckedIds = Session["CheckedIds"] as List<Guid>;

            if (sessionIds != null)
            {
                Session["IsMinus"] = true;
            }


            if (IsSelectAll && !IsChecked && LeadProfileId != "")
            {
                uncheckedIds.Add(Guid.Parse(LeadProfileId));
                if (sessionIds == null)
                {
                    sessionIds = uncheckedIds;
                }
                else
                {
                    sessionIds = uncheckedIds.Concat(sessionIds).ToList();
                }

                Session["uncheck"] = sessionIds;
            }
            else if (IsSelectAll && IsChecked && LeadProfileId != "")
            {
                sessionIds.Remove(Guid.Parse(LeadProfileId));
                Session["uncheck"] = sessionIds;
                if (sessionIds == null)
                {
                    Session.Remove("IsMinus");
                }
            }

            else if (!IsSelectAll && IsChecked && LeadProfileId != "")
            {
                checkedIds.Add(Guid.Parse(LeadProfileId));
                if (SessionCheckedIds == null)
                {
                    SessionCheckedIds = checkedIds;
                }
                else
                {
                    SessionCheckedIds = checkedIds.Concat(SessionCheckedIds).ToList();
                }

                Session["CheckedIds"] = SessionCheckedIds;
            }
            else if (!IsSelectAll && !IsChecked && LeadProfileId != "")
            {
                SessionCheckedIds.Remove(Guid.Parse(LeadProfileId));
                Session["CheckedIds"] = SessionCheckedIds;

            }

            else if (IsSelectAll && !IsChecked && LeadProfileId == "")
            {
                Session.Remove("CheckedIds");
            }
            else if (!IsSelectAll && !IsChecked && LeadProfileId == "")
            {
                Session.Remove("uncheck");
                Session.Remove("CheckedIds");
            }
            bool count = false;
            var uncheckSessionCount = Session["uncheck"] as List<Guid>;
            if (sessionIds != null && uncheckSessionCount != null)
            {
                if (uncheckSessionCount.Count == 0)
                {
                    count = true;
                }
            }
            return count;
        }



        //public bool RecordsHandling(bool IsSelectAll, bool IsChecked, string LeadProfileId)
        //{
        //    //Session.Remove("CheckedIds");
        //    var uncheckedIds = new List<Guid>();
        //    var checkedIds = new List<Guid>();

        //    var sessionIds = Session["uncheck"] as List<Guid>;
        //    var SessionCheckedIds = Session["CheckedIds"] as List<Guid>;

        //    if (sessionIds != null)
        //    {
        //        Session["IsMinus"] = true;
        //    }


        //    if (IsSelectAll == true && IsChecked == false && LeadProfileId != "")
        //    {
        //        uncheckedIds.Add(Guid.Parse(LeadProfileId));
        //        if (sessionIds == null)
        //        {
        //            sessionIds = uncheckedIds;
        //        }
        //        else
        //        {
        //            sessionIds = uncheckedIds.Concat(sessionIds).ToList();
        //        }

        //        Session["uncheck"] = sessionIds;
        //    }
        //    else if (IsSelectAll == true && IsChecked == true && LeadProfileId != "")
        //    {
        //        sessionIds.Remove(Guid.Parse(LeadProfileId));
        //        Session["uncheck"] = sessionIds;
        //        if (sessionIds == null)
        //        {
        //            Session.Remove("IsMinus");
        //        }
        //    }

        //    else if (IsSelectAll == false && IsChecked == false && LeadProfileId != "")
        //    {
        //        checkedIds.Add(Guid.Parse(LeadProfileId));
        //        if (SessionCheckedIds == null)
        //        {
        //            SessionCheckedIds = checkedIds;
        //        }
        //        else
        //        {
        //            SessionCheckedIds = checkedIds.Concat(SessionCheckedIds).ToList();
        //        }

        //        Session["CheckedIds"] = SessionCheckedIds;
        //    }
        //    else if (IsSelectAll == false && IsChecked == false && LeadProfileId != "")
        //    {
        //        SessionCheckedIds.Remove(Guid.Parse(LeadProfileId));
        //        Session["CheckedIds"] = SessionCheckedIds;

        //    }

        //    else if (IsSelectAll == true && IsChecked == false && LeadProfileId == "")
        //    {
        //        Session.Remove("CheckedIds");
        //    }
        //    else if (IsSelectAll == false && IsChecked == false && LeadProfileId == "")
        //    {
        //        Session.Remove("uncheck");
        //        Session.Remove("CheckedIds");
        //    }
        //    bool count = false;
        //    var uncheckSessionCount = Session["uncheck"] as List<Guid>;
        //    if (sessionIds != null && uncheckSessionCount != null)
        //    {
        //        if (uncheckSessionCount.Count == 0)
        //        {
        //            count = true;
        //        }
        //    }
        //    return count;
        //}

        public bool AccRecordsHandling(bool IsSelectAll, bool IsChecked, string CompanyId)
        {
            //Session.Remove("CheckedIds");
            var uncheckedIds = new List<Guid>();
            var checkedIds = new List<Guid>();

            var sessionIds = Session["AccountUncheck"] as List<Guid>;
            var SessionCheckedIds = Session["AccountCheckedIds"] as List<Guid>;

            if (sessionIds != null)
            {
                Session["IsAccountMinus"] = true;
            }
            if (IsSelectAll == true && IsChecked == false && CompanyId != "")
            {
                uncheckedIds.Add(Guid.Parse(CompanyId));
                if (sessionIds == null)
                {
                    sessionIds = uncheckedIds;
                }
                else
                {
                    sessionIds = uncheckedIds.Concat(sessionIds).ToList();
                }

                Session["AccountUncheck"] = sessionIds;
            }
            else if (IsSelectAll == true && IsChecked == true && CompanyId != "")
            {
                sessionIds.Remove(Guid.Parse(CompanyId));
                Session["AccountUncheck"] = sessionIds;
            }

            else if (IsSelectAll == false && IsChecked == true && CompanyId != "")
            {
                checkedIds.Add(Guid.Parse(CompanyId));
                if (SessionCheckedIds == null)
                {
                    SessionCheckedIds = checkedIds;
                }
                else
                {
                    SessionCheckedIds = checkedIds.Concat(SessionCheckedIds).ToList();
                }

                Session["AccountCheckedIds"] = SessionCheckedIds;
            }
            else if (IsSelectAll == false && IsChecked == false && CompanyId != "")
            {
                SessionCheckedIds.Remove(Guid.Parse(CompanyId));
                Session["AccountCheckedIds"] = SessionCheckedIds;

            }

            else if (IsSelectAll == true && IsChecked == false && CompanyId == "")
            {
                Session.Remove("AccountCheckedIds");
            }
            else if (IsSelectAll == false && IsChecked == false && CompanyId == "")
            {
                Session.Remove("AccountUncheck");
                Session.Remove("AccountCheckedIds");
            }

            bool count = false;
            var uncheckSessionCount = Session["AccountUncheck"] as List<Guid>;
            if (sessionIds != null && uncheckSessionCount != null)
            {
                if (uncheckSessionCount.Count == 0)
                {
                    count = true;
                }
            }



            return count;
        }
    }
}

