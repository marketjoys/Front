using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using InfoJoy.WebUI.Models;
using InfoJoy.Data;
using System.Text;
using System.Data;
using InfoJoy.CommonUtility;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;
using RestSharp;
using System.Configuration;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    [SessionTimeOut]
    [AdminRole]
    public class SearchController : Controller
    {

        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult SearchView()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;

            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SearchView", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                Session.Remove("UpdatePageNumber");
                Session.Remove("UpdateRows");

                var readTask = result.Content.ReadAsStringAsync();
                SearchViewModel data = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);
                Session["DefaultSearch"] = data.headers;
                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult AccountSearchView()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;

            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID.ToString());
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SearchView_Account", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                Session.Remove("UpdatePageNumber");
                Session.Remove("UpdateRows");
                var readTask = result.Content.ReadAsStringAsync();
                SearchViewModel data = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);

                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult BindSearchFilters(string search, string FieldType)
        {
            BindFilters filter = new BindFilters();
            //var dict = new Dictionary<string, string>();
            //dict.Add("search", search);
            //dict.Add("FieldType", FieldType);
            filter.search = search;
            filter.FieldType = FieldType;
            var json = JsonConvert.SerializeObject(filter);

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
        [HttpPost]
        public ActionResult GetContactsSearchResult(SearchModel model)
        {

            int PageVal = Convert.ToInt32(Session["PageNumber"]);
            int RowsPerPageVal = Convert.ToInt32(Session["RowsPerPage"]);
            int UpdatePageNumber = Convert.ToInt32(Session["UpdatePageNumber"]);
            int UpdateRows = Convert.ToInt32(Session["UpdateRows"]);

            var pagingentity = new PaginationEntity();
            pagingentity.PageNumber = PageVal;
            pagingentity.RowsPerPage = RowsPerPageVal;
            pagingentity.UpdatePageNumber = UpdatePageNumber;
            pagingentity.UpdateRows = UpdateRows;
            var parammodel = new AdminContactSearchParamAndPagingModel();
            parammodel.paging = pagingentity;
            parammodel.param = model;
            var datamodel = JsonConvert.SerializeObject(parammodel);
            //var Jsonpaging = JsonConvert.SerializeObject(pagingentity);


            var content = new StringContent(datamodel, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetContactSearch", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {

                var readTask = result.Content.ReadAsStringAsync();
                SearchViewModel data = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);
                Session["ContactsSearch"] = data.headers;
                Session["SearchParameters"] = data.ContactSearchParam;
                Session["Contacts_sorting"] = data.headers;
                Session.Remove("Adminuncheck");
                Session.Remove("AdminCheckedIds");
                Session.Remove("PageNumber");
                Session.Remove("RowsPerPage");
                if (data.headers.Count == 0)
                {
                    return PartialView("_NoRecordsFound", data);

                }
                else
                {
                    return PartialView("_ContactsSearch", data);

                }
            }
            else
            {
                return Json("Error Partial");
            }

        }
        public ActionResult RecordsHandling(bool IsSelectAll, bool IsChecked, string LeadProfileId)
        {
            //// var CheckedJson = JsonConvert.SerializeObject(CheckedIDs);
            //var dict = new Dictionary<string, string>();
            //dict.Add("IsSelectAll", IsSelectAll.ToString());
            //dict.Add("IsChecked", IsChecked.ToString());
            //dict.Add("LeadProfileId", LeadProfileId);
            //var Data = JsonConvert.SerializeObject(dict);
            //var content = new StringContent(Data, Encoding.UTF8, "application/json");
            //HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SearchApi/RecordsHandling", content).Result;
            var res = RecordsHandling_Api(IsSelectAll.ToString(), IsSelectAll.ToString(), LeadProfileId);
            return Json(res);
            //var result = response;
            //if (result.IsSuccessStatusCode)
            //{
            //    var readTask = result.Content.ReadAsStringAsync();
            //    return Json(readTask.Result, JsonRequestBehavior.AllowGet);

            //}
            //else
            //{
            //    return RedirectToAction("Error", "Error");

            //}

        }

        public bool RecordsHandling_Api(string IsSelectAll, string IsChecked, string LeadProfileId)
        {
            //Session.Remove("CheckedIds");
            var uncheckedIds = new List<Guid>();
            var checkedIds = new List<Guid>();

            var sessionIds = Session["Adminuncheck"] as List<Guid>;
            var SessionCheckedIds = Session["AdminCheckedIds"] as List<Guid>;

            if (sessionIds != null)
            {
                Session["IsMinus"] = true;
            }


            if (IsSelectAll == "True" && IsChecked == "False" && LeadProfileId != "")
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

                Session["Adminuncheck"] = sessionIds;
            }
            else if (IsSelectAll == "True" && IsChecked == "True" && LeadProfileId != "")
            {
                sessionIds.Remove(Guid.Parse(LeadProfileId));
                Session["Adminuncheck"] = sessionIds;
                if (sessionIds == null)
                {
                    Session.Remove("IsMinus");
                }
            }

            else if (IsSelectAll == "False" && IsChecked == "True" && LeadProfileId != "")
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

                Session["AdminCheckedIds"] = SessionCheckedIds;
            }
            else if (IsSelectAll == "False" && IsChecked == "False" && LeadProfileId != "")
            {
                SessionCheckedIds.Remove(Guid.Parse(LeadProfileId));
                Session["AdminCheckedIds"] = SessionCheckedIds;

            }

            else if (IsSelectAll == "True" && IsChecked == "False" && LeadProfileId == "")
            {
                Session.Remove("AdminCheckedIds");
            }
            else if (IsSelectAll == "False" && IsChecked == "False" && LeadProfileId == "")
            {
                Session.Remove("Adminuncheck");
                Session.Remove("AdminCheckedIds");
            }
            bool count = false;
            var uncheckSessionCount = Session["Adminuncheck"] as List<Guid>;
            if (sessionIds != null && uncheckSessionCount != null)
            {
                if (uncheckSessionCount.Count == 0)
                {
                    count = true;
                }
            }
            return count;
        }



        public ActionResult Pagination(string ButtonType, int RowsPerPage, string IsChecked, ListRecordsModel UncheckedIds, string SortColumn, string SortType)
        {
            if (SortType != null && SortColumn != null && ButtonType == "")
            {
                Session.Remove("PageNumber");
                Session.Remove("UpdatePageNumber");
            }
            if (ButtonType == "OnPageRecords")
            {
                Session.Remove("PageNumber");
            }
            int PageNumber = Convert.ToInt32(Session["PageNumber"]);
            int UpdatePageNumber = Convert.ToInt32(Session["UpdatePageNumber"]);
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

                Session["PageNumber"] = PageNumber;
            }
            else if (ButtonType == "Previous")
            {
                PageNumber = PageNumber - 1;
                Session["PageNumber"] = PageNumber;
            }
            else
            {
                PageNumber = 1;
            }


            Session["ButtonType"] = ButtonType;
            Session["RowsPerPage"] = RowsPerPage;
            if (Session["Contact_SortColumn"] != null && SortColumn == null)
            {
                SortColumn = Session["Contact_SortColumn"].ToString();
                SortType = Session["Contact_SortType"].ToString();
            }
            if (SortColumn != null && SortType != null)
            {
                Session["Contact_SortColumn"] = SortColumn;
                Session["Contact_SortType"] = SortType;
            }


            if (Session["Contact_SortColumn"] == null)
            {
                SortColumn = "Email";
                SortType = "Asc";
            }



            Session["ButtonType"] = ButtonType;
            Session["RowsPerPage"] = RowsPerPage;

            //var jsonIds = JsonConvert.SerializeObject(UncheckedIds);
            //var dict = new Dictionary<string, string>();
            //dict.Add("ButtonType", ButtonType);
            //dict.Add("RowsPerPage", RowsPerPage.ToString());
            //dict.Add("SortColumn", SortColumn);
            //dict.Add("SortType", SortType); /*dict.Add("IsSort", 'true');*/
            //dict.Add("IsChecked", IsChecked);
            //dict.Add("UnchekedIdsJson", jsonIds);

            var SearchParameters = Session["SearchParameters"] as ContactSearchParamEntity;
            var paginationmodel = new PaginationModel();
            paginationmodel.contactsearchparam = SearchParameters;
            paginationmodel.ButtonType = ButtonType;
            paginationmodel.RowsPerPage = RowsPerPage;
            paginationmodel.SortColumn = SortColumn;
            paginationmodel.SortType = SortType;
            paginationmodel.IsChecked = IsChecked;
            paginationmodel.Adminuncheck = Session["Adminuncheck"] as List<Guid>;
            paginationmodel.pagingentity.PageNumber = PageNumber;
            paginationmodel.pagingentity.UpdatePageNumber = UpdatePageNumber;
            paginationmodel.AdminCheckedIds = Session["AdminCheckedIds"] as List<Guid>;



            var jsondata = JsonConvert.SerializeObject(paginationmodel);
            var content = new StringContent(jsondata, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("Pagination", content).Result;
            var result = response;

            if (result.IsSuccessStatusCode)
            {

                var readTask = result.Content.ReadAsStringAsync();
                Session.Remove("UpdatePageNumber");
                Session.Remove("UpdateRows");
                SearchViewModel data = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);
                return PartialView("_ContactsSearch", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        public ActionResult AccountPagination(string ButtonType, int RowsPerPage, string IsChecked, string SortColumn, string SortType)
        {
            if (SortType != null && SortColumn != null && ButtonType == "")
            {
                Session.Remove("PageNumber");
                Session.Remove("UpdateAccPageNum");
            }

            if (ButtonType == "OnPageRecords")
            {
                Session.Remove("PageNumber");
            }
            int PageNumber = Convert.ToInt32(Session["PageNumber"]);
            int UpdatePageNumber = Convert.ToInt32(Session["UpdateAccPageNum"]);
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

                Session["PageNumber"] = PageNumber;
            }
            else if (ButtonType == "Previous")
            {
                PageNumber = PageNumber - 1;
                Session["PageNumber"] = PageNumber;
            }
            else
            {
                PageNumber = 1;
            }

            if (Session["Account_SortColumn"] != null && SortColumn == null)
            {
                SortColumn = Session["Account_SortColumn"].ToString();
                SortType = Session["Account_SortType"].ToString();
            }
            if (SortColumn != null && SortType != null)
            {
                Session["Account_SortColumn"] = SortColumn;
                Session["Account_SortType"] = SortType;
            }


            if (Session["Account_SortColumn"] == null)
            {
                SortColumn = "CompanyName";
                SortType = "Asc";
            }
            //var dict = new Dictionary<string, string>();
            //dict.Add("ButtonType", ButtonType);
            //dict.Add("RowsPerPage", RowsPerPage.ToString());
            //dict.Add("SortColumn", SortColumn);
            //dict.Add("SortType", SortType);
            //dict.Add("IsChecked", IsChecked);
            PaginationModelAccount model = new PaginationModelAccount();

            var SearchParameters = Session["AccSearchParameters"] as AccountSearchParam;
            model.Accountsearchparam = SearchParameters;
            model.ButtonType = ButtonType;
            model.RowsPerPage = RowsPerPage;
            model.SortColumn = SortColumn;
            model.SortType = SortType;
            model.SortType = IsChecked;

            var Data = JsonConvert.SerializeObject(model);

            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AccountPagination", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {

                Session.Remove("UpdateAccPageNum");
                var readTask = result.Content.ReadAsStringAsync();
                SearchViewModel data = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);
                return PartialView("_AccountsSearch", data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }


        [HttpPost]
        public ActionResult GetAccountsSearchResult(SearchModel model)
        {
            int UpdatePageNumber = Convert.ToInt32(Session["UpdateAccPageNum"]);
            AdminAccountSearchParamAndPagingModel data = new AdminAccountSearchParamAndPagingModel();
            data.paging.UpdatePageNumber = Convert.ToInt32(Session["UpdateAccPageNum"]);
            data.param = model;
            var Data = JsonConvert.SerializeObject(data);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("GetAccountsSearch", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                SearchViewModel Modelview = JsonConvert.DeserializeObject<SearchViewModel>(readTask.Result);
                Session["AccSearchParameters"] = Modelview.accountsearchparam;
                Session["AccountsSearch"] = Modelview.headers;
                Session.Remove("PageNumber");
                Session.Remove("RowsPerPage");
                Session.Remove("AdminAccountUncheck");
                Session.Remove("AdminAccountCheckedIds");
                Session["AccountSearchCount"] = Modelview.SearchCount;
                if (Modelview.headers.Count == 0)
                {
                    return PartialView("_NoRecordsFound", Modelview);

                }
                else
                {
                    return PartialView("_AccountsSearch", Modelview);

                }
            }
            else
            {
                return Json("Error Partial");
            }

        }


        [HttpPost]
        public ActionResult UpdateContacts(ContactsProfileEntity entity)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            entity.UserID = UserContext.UserId;
            var Data = JsonConvert.SerializeObject(entity);
            var dictionary = new Dictionary<string, string>();
            dictionary.Add("entity", Data);
            //dictionary.Add("UserId", userid.ToString());
            var JsonData = JsonConvert.SerializeObject(dictionary);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateContacts", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {

                var readTask = result.Content.ReadAsStringAsync();
                Result res = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(res);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        [HttpPost]
        public ActionResult UpdateBulkContacts(ContactsProfileEntity entity)
        {
            var UserContext = Session["UserContext"] as UserDetails;

            var param = Session["SearchParameters"] as ContactSearchParamEntity;
            ContactSearchParamAndContactProfileModel model = new ContactSearchParamAndContactProfileModel();
            model.profileentity.UserID = UserContext.UserId;
            model.paramentity = param;


            //var dictionary = new Dictionary<string, string>();
            //dictionary.Add("entity", Data);

            var JsonData = JsonConvert.SerializeObject(model);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateBulkContacts", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result res = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(res);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        [HttpPost]
        public ActionResult UpdateBulkAccounts(ContactsProfileEntity entity)
        {
            var Data = JsonConvert.SerializeObject(entity);
            var dictionary = new Dictionary<string, string>();
            dictionary.Add("entity", Data);
            var JsonData = JsonConvert.SerializeObject(dictionary);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateBulkAccount", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result res = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(res);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        [HttpPost]
        public ActionResult UpdateAccounts(ContactsProfileEntity entity)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            entity.UserID = UserContext.UserId;
            var Data = JsonConvert.SerializeObject(entity);
            var dictionary = new Dictionary<string, string>();
            dictionary.Add("entity", Data);
            //dictionary.Add("UserId", userid.ToString());
            var JsonData = JsonConvert.SerializeObject(dictionary);
            var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateAccounts", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result res = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(res);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }
        public ActionResult DeleteRecords(string Email, string Leadprofileid)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("Email", Email);
            dict.Add("Leadprofileid", Leadprofileid);
            var Data = JsonConvert.SerializeObject(dict);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteRecords", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
        }

        public ActionResult DownloadAccountsResult(SearchModel model)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            model.UserId = UserID.ToString();
            var Data = JsonConvert.SerializeObject(model);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadAccountsResult", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                return Json("Success");
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        public ActionResult DownloadEntireContactsResult(SearchModel model)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = UserContext.UserId;
            Task.Run(() =>
            {

                model.UserId = UserID.ToString();
                var Data = JsonConvert.SerializeObject(model);
                var content = new StringContent(Data, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DownloadEntireContactsResult", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    //return Json("Success");
                }
                else
                {
                    //return RedirectToAction("Error", "Error");
                }
            });
            return Json("Processing");

        }

        public ActionResult Sorting(string ColumnName, string SortType)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("ColumnName", ColumnName);
            dict.Add("SortType", SortType);
            var Data = JsonConvert.SerializeObject(dict);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("Sorting", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }

        private string FixApiResponseString(string input)
        {
            input = input.Replace("\\", string.Empty);
            input = input.Trim('"');
            return input;
        }

        public ActionResult InsertActivity(string FileName)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            var userid = UserContext.UserId;
            var dict = new Dictionary<string, string>();
            dict.Add("FileName", FileName); dict.Add("UserId", userid.ToString());
            var Data = JsonConvert.SerializeObject(dict);
            var content = new StringContent(Data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("InsertActivity", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                return Json(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }
        //public ActionResult AccRecordsHandling(bool IsSelectAll, bool IsChecked, string CompanyId)
        //{
        //// var CheckedJson = JsonConvert.SerializeObject(CheckedIDs);
        //var dict = new Dictionary<string, string>();
        //dict.Add("IsSelectAll", IsSelectAll.ToString());
        //dict.Add("IsChecked", IsChecked.ToString());
        //dict.Add("CompanyId", CompanyId);
        //var Data = JsonConvert.SerializeObject(dict);
        //var content = new StringContent(Data, Encoding.UTF8, "application/json");
        //HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SearchApi/AccRecordsHandling", content).Result;
        //var result = response;
        //if (result.IsSuccessStatusCode)
        //{
        //    var readTask = result.Content.ReadAsStringAsync();
        //    return Json(readTask.Result, JsonRequestBehavior.AllowGet);

        //}
        //else
        //{
        //    return RedirectToAction("Error", "Error");

        //}

        //}


        //public ActionResult GetCheckboxCount(bool IsContact)
        //{
        //    var dict = new Dictionary<string, bool>();
        //    dict.Add("IsContact", IsContact);
        //    var Jsonstr = JsonConvert.SerializeObject(dict);
        //    var content = new StringContent(Jsonstr, Encoding.UTF8, "application/json");
        //    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SearchApi/GetCheckboxCount", content).Result;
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


        public ActionResult GetCheckboxCount(bool IsContact)
        {
            int count = 0;
            if (IsContact)
            {
                var SessionCheckedIds = Session["AdminCheckedIds"] as List<Guid>;
                if (SessionCheckedIds != null)
                {
                    count = SessionCheckedIds.Count();

                }
            }
            else
            {
                var SessionCheckedIds = Session["AdminAccountCheckedIds"] as List<Guid>;
                if (SessionCheckedIds != null)
                {
                    count = SessionCheckedIds.Count();

                }

            }
            return Json(count);

        }

        public bool AccRecordsHandling(string IsSelectAll, string IsChecked, string CompanyId)
        {
            //Session.Remove("CheckedIds");
            var uncheckedIds = new List<Guid>();
            var checkedIds = new List<Guid>();

            var sessionIds = Session["AdminAccountUncheck"] as List<Guid>;
            var SessionCheckedIds = Session["AdminAccountCheckedIds"] as List<Guid>;

            if (sessionIds != null)
            {
                Session["AdminIsAccountMinus"] = true;
            }
            if (IsSelectAll == "True" && IsChecked == "False" && CompanyId != "")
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

                Session["AdminAccountUncheck"] = sessionIds;
            }
            else if (IsSelectAll == "True" && IsChecked == "True" && CompanyId != "")
            {
                sessionIds.Remove(Guid.Parse(CompanyId));
                Session["AdminAccountUncheck"] = sessionIds;
            }

            else if (IsSelectAll == "False" && IsChecked == "True" && CompanyId != "")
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

                Session["AdminAccountCheckedIds"] = SessionCheckedIds;
            }
            else if (IsSelectAll == "False" && IsChecked == "False" && CompanyId != "")
            {
                SessionCheckedIds.Remove(Guid.Parse(CompanyId));
                Session["AdminAccountCheckedIds"] = SessionCheckedIds;

            }

            else if (IsSelectAll == "True" && IsChecked == "False" && CompanyId == "")
            {
                Session.Remove("AdminAccountCheckedIds");
            }
            else if (IsSelectAll == "False" && IsChecked == "False" && CompanyId == "")
            {
                Session.Remove("AdminAccountUncheck");
                Session.Remove("AdminAccountCheckedIds");
            }

            bool count = false;
            var uncheckSessionCount = Session["AdminAccountUncheck"] as List<Guid>;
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