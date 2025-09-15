using Architecture.Foundation.UtilityServices;
using InfoJoy.CommonUtility;
using InfoJoy.Data;
using InfoJoy.WebUI.Models;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace InfoJoy.WebUI.Controllers
{

    public class updatePlanController : Controller
    {

        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult ChangePlan(string ZohoPlanCode, string ZohoCustomerId, string ExistingZohoPlanCode, int Userlimit)
        {

            var UserContext = Session["UserContext"] as UserDetails;
            var tenantId = UserContext.TenantId;
            var UserEmail = UserContext.UserEmail;
            var UserPlanDetails = Session["CurrrentSubscriptionDetails"] as UpdatePlanViewModel;
            var code = Guid.NewGuid();
            TempData["ValidationCode"] = code;
            string HostedPageLink;
            var ZohoFreePlanCode = ConfigurationManager.AppSettings["ZohoFreePlanCode"];
            if (ZohoFreePlanCode == ExistingZohoPlanCode)
            {
                var zPlan = ZohoUtility.GetPlanDetails(ZohoPlanCode);
                var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(ZohoCustomerId);
                var mainURL = ConfigurationManager.AppSettings["WebAppBaseAddress"];

                var IsCancelOldSubscription = (ZohoSubscription != null) ? ZohoUtility.CancelFreeSubscription(ZohoSubscription.subscription_id) : true;

                var returnFreeToPaidURL = mainURL + "updatePlan/UpgradePlan?customer_id=" + ZohoCustomerId + "&plan_code=" + ZohoPlanCode + "&TenantId=" + tenantId + "&IsFreeToPaid=" + true + "&Userlimit=" + Userlimit + "&UserEmail=" + UserEmail;
                var hostedPageFreeToPaid = ZohoUtility.CreateHostedBillingPage(ZohoCustomerId, zPlan, returnFreeToPaidURL);
                HostedPageLink = hostedPageFreeToPaid.url;
                Redirect(HostedPageLink);
            }
            else
            {
                var zPlan = ZohoUtility.GetPlanDetails(ZohoPlanCode);
                var end_of_term = true;
                if (zPlan.recurring_price <= UserPlanDetails.Price)
                {
                    end_of_term = false;
                }
                var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(ZohoCustomerId);
                var mainURL = ConfigurationManager.AppSettings["WebAppBaseAddress"]; var returnURL = mainURL + "updatePlan/UpgradePlan?code=" + "" + "&customer_id=" + ZohoCustomerId + "&plan_code=" + ZohoPlanCode + "&tenantId=" + tenantId + "&IsFreeToPaid=" + false + "&Userlimit=" + Userlimit + "&UserEmail=" + UserEmail;
                var hostedPage = ZohoUtility.CreateUpdateSubscriptionBillingPage(ZohoSubscription.subscription_id, zPlan, returnURL, end_of_term);
                HostedPageLink = hostedPage.url;
                return Redirect(HostedPageLink);
            }
            return Redirect(HostedPageLink);

        }
        // GET: updatePlan
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult updatePlan()
        {
            var UserContext = Session["UserContext"] as UserDetails;
            //var client = new RestClient(baseURL + "UpdatePlan");
            //IRestRequest request = new RestRequest();
            //request.Method = Method.GET;
            //request.RequestFormat = DataFormat.Json;
            //request.AddParameter("TenantID", UserContext.TenantId);
            //var response = client.Execute(request);


            var dict = new Dictionary<string, Guid>();
            dict.Add("TenantID", UserContext.TenantId);
            var json = JsonConvert.SerializeObject(dict);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdatePlan", content).Result;
            if (response.IsSuccessStatusCode)
            {
                var readTask = response.Content.ReadAsStringAsync();
                UpdatePlanViewModel data = JsonConvert.DeserializeObject<UpdatePlanViewModel>(readTask.Result);
                Session["CurrrentSubscriptionDetails"] = data;
                Session["AvailableCredit"] = data.CreditPerCycle;
                return View(data);
            }
            return View();
        }
        public ActionResult DowngradeRequest(DowngradeRequestEntity RequestEntity)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            RequestEntity.TenantId = UserContext.TenantId.ToString();
            RequestEntity.UserEmail = UserContext.UserEmail;
            var json = JsonConvert.SerializeObject(RequestEntity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DowngradeRequest", content).Result;
            if (response.IsSuccessStatusCode)
            {
                return Json("Downgrade request accepted");
            }
            return RedirectToAction("Error", "Error");

        }
        public ActionResult UpdateCard(string ZohoCustomerId)
        {
            var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(ZohoCustomerId);
            var mainURL = ConfigurationManager.AppSettings["WebAppBaseAddress"];
            var returnFreeToPaidURL = mainURL + "updatePlan/CardUpdated?customer_id=" + ZohoCustomerId;
            var hostedPage = ZohoUtility.CreateUpdateCardPage(ZohoSubscription.subscription_id, returnFreeToPaidURL);
            return Redirect(hostedPage.url);

        }
        public ActionResult CancelSubscription(string ZohoCustomerId)
        {
            var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(ZohoCustomerId);
            var cancelsurrentplan = ZohoUtility.CancelFreeSubscription(ZohoSubscription.subscription_id);
            var plan_code = ConfigurationManager.AppSettings["ZohoFreePlanCode"];
            var ZohoSubscriptionId = ZohoUtility.AssignFreePlan_Register(ZohoCustomerId, plan_code);
            CancelPlanEntity entity = new CancelPlanEntity();
            var UserContext = Session["UserContext"] as UserDetails;
            entity.TenantId = UserContext.TenantId;
            entity.UserEmail = UserContext.UserEmail;
            entity.ZohoCustomerId = ZohoCustomerId;
            entity.ZohoSubscriptionId = ZohoSubscriptionId;
            var dict = new Dictionary<string, string>();
            dict.Add("ZohoCustomerId", ZohoCustomerId);
            dict.Add("ZohoSubscriptionId", ZohoSubscriptionId);
            dict.Add("TenantId", ZohoSubscriptionId);
            var jVal = JsonConvert.SerializeObject(entity);
            var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("CancelPlan", conVal).Result;
            return RedirectToAction("updatePlan", "updatePlan", ViewBag.StatusMsg = InfoJoyResourceFile.MsgSubscriptionCancel);
        }
        public ActionResult CardUpdated(string ZohoSubscription)
        {
            //TempData["StatusMsg"] = sngid;

            return RedirectToAction("updatePlan", "updatePlan", ViewBag.StatusMsg = InfoJoyResourceFile.MsgCardUpdateSuccess);

        }
        public ActionResult AssignPaidPlan()
        {
            RegistrationEntity entity = new RegistrationEntity();
            entity.AboutUs = AFUtility.UtilityService.Dycrypt(Request.QueryString["about_us"]);
            entity.ZohoCustomerId = Request.QueryString["customer_id"];
            //entity. = AFUtility.UtilityService.Dycrypt(Request.QueryString["plan_code"]);
            entity.SubscriptionMasterId = Int16.Parse(Request.QueryString["SubscriptionMasterId"]);
            entity.ContactNumber = AFUtility.UtilityService.Dycrypt(Request.QueryString["ContactNumber"]);
            entity.Description = AFUtility.UtilityService.Dycrypt(Request.QueryString["Description"]);
            entity.Email = AFUtility.UtilityService.Dycrypt(Request.QueryString["Email"]);
            entity.FirstName = AFUtility.UtilityService.Dycrypt(Request.QueryString["Firstname"]);
            entity.LastName = AFUtility.UtilityService.Dycrypt(Request.QueryString["LastName"]);
            entity.IsAnnual = bool.Parse(Request.QueryString["IsAnnual"]);
            entity.Password = AFUtility.UtilityService.Dycrypt(Request.QueryString["Password"]);
            entity.SecurityStamp = new Guid(Request.QueryString["SecurityStamp"]);
            entity.Title = AFUtility.UtilityService.Dycrypt(Request.QueryString["Title"]);
            entity.UserID = AFUtility.UtilityService.Dycrypt(Request.QueryString["UserID"]);
            var trn = ZohoUtility.GetTransactionDetails(entity.ZohoCustomerId);
            var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(entity.ZohoCustomerId);
            entity.ZohoTransactionId = trn.transaction_id;
            entity.Amount = trn.amount;
            entity.StartDate = ZohoSubscription.last_billing_at;
            entity.EndDate = ZohoSubscription.next_billing_at;
            entity.TransactionDate = trn.date;
            //var file = Directory.GetFiles(Server.MapPath(Url.Content("~/Content/img")));
            //entity.Image = file;
            entity.ZohoSubscriptionId = ZohoSubscription.subscription_id;
            var json = JsonConvert.SerializeObject(entity);
            //var url = Request.Url.Scheme;
            //var Host = Request.Url.Host;
            //url = url + "://" + Host + "/";
            //url = url + Host;
            var token = ConfigurationManager.AppSettings["token"];
            var BaseUri = ConfigurationManager.AppSettings["ApiBaseAddress"];
            HttpClient webapiclient = new HttpClient();
            webapiclient.BaseAddress = new Uri(BaseUri);
            webapiclient.DefaultRequestHeaders.Clear();
            webapiclient.DefaultRequestHeaders.Authorization
                        = new AuthenticationHeaderValue("authorization-infojoy", token);
            webapiclient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = webapiclient.PostAsync("RegisterTenant_AfterZoho", content).Result;
            var res = response;
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<RegistrationCompleteEntity>(readTask.Result);
                if (result.Result == true)
                {
                    LoginViewModel data = new LoginViewModel();
                    data.Email = entity.Email;
                    var json2 = JsonConvert.SerializeObject(data);
                    var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
                    HttpResponseMessage response2 = webapiclient.PostAsync("GetUserContext", content2).Result;
                    var res2 = response2;
                    var UserIDs = new UserDetails();
                    if (res2.IsSuccessStatusCode)
                    {
                        var Task = res2.Content.ReadAsStringAsync();
                        UserIDs = JsonConvert.DeserializeObject<UserDetails>(Task.Result);
                    }
                    var encryptedUserId = AFUtility.UtilityService.Encrypt(UserIDs.UserId.ToString());
                    var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = encryptedUserId },
                        protocol: Request.Url.Scheme);
                    var mailParam = new ComposeMailParams()
                    {
                        UserEmailId = ConfigurationManager.AppSettings["email"],
                        Body = InfoJoyResourceFile.EmailTemplateRegistration.Replace("{0}", callbackUrl),
                        MailTo = entity.Email,
                        Subject = "Welcome To Infojoy : Account Created"
                    };

                    Mail.SendMail(mailParam, mailParam.UserEmailId);
                    var baseuri = ConfigurationManager.AppSettings["WebAppBaseAddress"];
                    return Redirect(baseuri + "updatePlan/RegistrationComplete");
                }
            }
            return View();
        }

        [AllowAnonymous]
        public ActionResult RegistrationComplete()
        {
            return View();
        }

        public ActionResult UpgradePlan(string customer_id, string plan_code, string tenantid, bool IsFreeToPaid, string Userlimit, string UserEmail)
        {
            var trn = ZohoUtility.GetTransactionDetails(customer_id);
            var validationcode = TempData["ValidationCode"];
            var ZohoSubscription = ZohoUtility.GetSubscriptionDetails(customer_id);
            var UserPlanDetails = Session["CurrrentSubscriptionDetails"] as UpdatePlanViewModel;
            var entity = new UpgradePlanEntity()
            {
                TenantId = tenantid,
                ZohoCustomerId = customer_id,
                ZohoPlanCode = plan_code,
                IsFreeToPaidPlan = IsFreeToPaid,
                ZohoSubscriptionId = ZohoSubscription.subscription_id,
                StartDate = ZohoSubscription.last_billing_at,
                EndDate = ZohoSubscription.next_billing_at,
                ZohoTransactionId = trn.transaction_id,
                TransactionDate = trn.date,
                SubscriptionMasterId = UserPlanDetails.PlanDetails.Where(i => i.ZohoPlanCode == plan_code).First().SubscriptionMasterID,
                PayableAmountPerCycle = UserPlanDetails.PlanDetails.Where(i => i.ZohoPlanCode == plan_code).First().Price,
                Userlimit = Userlimit,
                UserEmail = UserEmail
            };
            var Details = ZohoUtility.GetCurrentSubscriptionDetails(ZohoSubscription.subscription_id);
            var BaseUri = ConfigurationManager.AppSettings["ApiBaseAddress"];

            HttpClient webapiclient = new HttpClient();
            webapiclient.BaseAddress = new Uri(BaseUri);
            webapiclient.DefaultRequestHeaders.Clear();
            webapiclient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = webapiclient.PostAsync("UpgradePlan_AfterZoho", content).Result;
            var res = response;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("updatePlan", "updatePlan", ViewBag.StatusMsg = InfoJoyResourceFile.MsgYouHaveSubscribed);
            }
            else
                return RedirectToAction("updatePlan", "updatePlan");
        }
    }
}