using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using InfoJoy.WebUI.Models;
using System.Web.Configuration;
using InfoJoy.Data;
using System.Configuration;
using InfoJoy.CommonUtility;
using System.Web.Security;
using System.IO;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Architecture.Foundation.UtilityServices;
using Microsoft.ApplicationInsights.Extensibility.Implementation;
using Owin;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin;
using InfoJoy.CommonUtility.Authentication;
using static InfoJoy.CommonUtility.Authentication.AuthAPI;

namespace InfoJoy.WebUI.Controllers
{

    [Authorize]

    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public AccountController()
        {
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        //GET: /Account/Login

        [AllowAnonymous]
        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        public ActionResult Login(string returnUrl)
        {

            if (Session["UserId"] != null)
            {
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    String[] arr = returnUrl.Split('/');
                    return RedirectToAction(arr[1], arr[0]);
                }
                else
                {
                    if (Session["UserRole"].ToString() == "SuperAdmin")
                        return RedirectToAction("DashboardView", "Dashboard");
                    else
                        return RedirectToAction("UserDashboardView", "DashboardUser");

                }


            }
            else
            {
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

        }




        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json.ToString(), Encoding.UTF8, "application/json");
            var Usercontext = new UserContextEntity();
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("IsEmailRegistered", content).Result;
            var res = response;
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                Usercontext = JsonConvert.DeserializeObject<UserContextEntity>(readTask.Result);
                if (!Usercontext.IsEmailExist)
                {
                    ModelState.AddModelError(string.Empty, "Invalid Credentials!");
                    return View(model);
                }
            }
            if (Usercontext.IsEmailConfirmed == true)
            {
                var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
                switch (result)
                {
                    case SignInStatus.Success:
                        if (model.RememberMe)
                        {
                            Response.Cookies["UserId"].Value = model.Email;
                            Response.Cookies["Pass"].Value = model.Password;
                            Response.Cookies["UserId"].Expires = DateTime.Now.AddDays(15);
                            Response.Cookies["Pass"].Expires = DateTime.Now.AddDays(15);
                        }
                        else if (!model.RememberMe)
                        {
                            Response.Cookies["UserId"].Expires = DateTime.Now.AddDays(-1);
                            Response.Cookies["Pass"].Expires = DateTime.Now.AddDays(-1);
                        }
                        else
                        {
                            FormsAuthentication.SetAuthCookie(model.Email, model.RememberMe);
                        }
                        var dictionary1 = new Dictionary<string, string>();
                        dictionary1.Add("Email", model.Email);
                        var jsonVal = JsonConvert.SerializeObject(dictionary1);
                        var contentVal = new StringContent(jsonVal, Encoding.UTF8, "application/json");
                        HttpResponseMessage responseV = GlobalVariable.webapiclient.PostAsync("GetUserContext", contentVal).Result;
                        if (responseV.IsSuccessStatusCode)
                        {
                            Session["UserContext"] = responseV.Content.ReadAsStringAsync();
                            var readTask = responseV.Content.ReadAsStringAsync();
                            var data = readTask.Result;
                            var UserContext = JsonConvert.DeserializeObject<UserDetails>(data);
                            UserContext.UserEmail = model.Email;
                            var ZohoSubDetails = ZohoUtility.GetSubscriptionDetails(UserContext.ZohoCustomerID);
                            if (UserContext.IsInternalUser && UserContext.UserRole.ToLower() != "superadmin")
                            {
                                var entity = new UpgradePlanEntity();
                                entity.StartDate = DateTime.UtcNow;
                                entity.EndDate = DateTime.UtcNow.AddMonths(1);
                                entity.ZohoTransactionId = "0000000000";
                                entity.ZohoAmount = 0;
                                entity.TransactionDate = DateTime.UtcNow;
                                entity.TenantId = UserContext.TenantId.ToString();
                                entity.ZohoPlanCode = ZohoSubDetails.name;
                                entity.IsInternalUser = UserContext.IsInternalUser;
                                //entity.ZohoPlanCode = ZohoSubDetails.plan.plan_code;

                                var jVal = JsonConvert.SerializeObject(entity);
                                var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UpdatePayment", conVal).Result;
                                if (resp.IsSuccessStatusCode)
                                {
                                    var paymentadded = true;
                                }

                                //}
                            }
                            //if (UserContext.UserRole.ToLower() != "superadmin" || !UserContext.IsInternalUser)
                            else
                            {
                                if (ZohoSubDetails.status.ToLower() != "live" && UserContext.PlanEndDate.Date.AddDays(15) >= DateTime.UtcNow)
                                {
                                    var dict = new Dictionary<string, string>();
                                    dict.Add("ZohoCustomerId", UserContext.ZohoCustomerID);
                                    var jVal = JsonConvert.SerializeObject(dict);
                                    var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("SuspendPlan", conVal).Result;
                                }
                                else if (ZohoSubDetails.status.ToLower() == "live" && UserContext.PlanEndDate <= DateTime.UtcNow)
                                {
                                    var trn = ZohoUtility.GetTransactionDetails(UserContext.ZohoCustomerID);
                                    if (trn != null)
                                    {
                                        var entity = new UpgradePlanEntity()
                                        {
                                            StartDate = ZohoSubDetails.last_billing_at,
                                            EndDate = ZohoSubDetails.next_billing_at,
                                            ZohoTransactionId = trn.transaction_id,
                                            ZohoAmount = trn.amount,
                                            TransactionDate = trn.date,
                                            TenantId = UserContext.TenantId.ToString(),
                                            IsInternalUser = UserContext.IsInternalUser,
                                            ZohoPlanCode = ZohoSubDetails.name
                                            //insert new paymentinfo
                                        };
                                        var jVal = JsonConvert.SerializeObject(entity);
                                        var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                        HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UpdatePayment", conVal).Result;
                                        if (resp.IsSuccessStatusCode)
                                        {
                                            var paymentadded = true;
                                        }
                                    }
                                }
                            }
                            ////else
                            ////{
                            //if (UserContext.IsInternalUser && UserContext.UserRole.ToLower() != "superadmin")
                            //{
                            //    var entity = new UpgradePlanEntity();
                            //    entity.StartDate = DateTime.UtcNow;
                            //    entity.EndDate = DateTime.UtcNow.AddMonths(1);
                            //    entity.ZohoTransactionId = "0000000000";
                            //    entity.ZohoAmount = 0;
                            //    entity.TransactionDate = DateTime.UtcNow;
                            //    entity.TenantId = UserContext.TenantId.ToString();
                            //    entity.ZohoPlanCode = ZohoSubDetails.name;
                            //    entity.IsInternalUser = UserContext.IsInternalUser;
                            //    //entity.ZohoPlanCode = ZohoSubDetails.plan.plan_code;

                            //    var jVal = JsonConvert.SerializeObject(entity);
                            //    var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                            //    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UpdatePayment", conVal).Result;
                            //    if (resp.IsSuccessStatusCode)
                            //    {
                            //        var paymentadded = true;
                            //    }

                            //    //}
                            //}
                            Session["UserContext"] = UserContext;
                            Session["UserId"] = UserContext.UserId;
                            Session["UserName"] = UserContext.UserFirstName + " " + UserContext.UserLastName;
                            Session["UserRole"] = UserContext.UserRole;
                            Session["LastLogin"] = UserContext.LastLoginDateTime;
                            Session["LastLoginUTC"] = UserContext.LastLoginDateTimeUTC;
                            Session["AvailableCredit"] = UserContext.AvailableCredit;
                            Session["UserTheme"] = UserContext.CssClassName;
                            Session["UserPlan"] = UserContext.UserPlanName;
                            Session["IsOwner"] = UserContext.IsOwner;
                            Session["IsPaymentSummaryEnable"] = UserContext.IsPaymentSummaryEnable;
                            Session["EnableDownload"] = UserContext.EnableDownload;
                            Session["PlanEndDate"] = UserContext.PlanEndDate.ToShortDateString();
                        }
                        return RedirectToLocal(returnUrl);
                    case SignInStatus.LockedOut:
                        return View("Lockout");
                    case SignInStatus.RequiresVerification:
                        return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                    case SignInStatus.Failure:
                    default:
                        ModelState.AddModelError("", InfoJoyResourceFile.MsgInvalidPassword);
                        return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", InfoJoyResourceFile.MsgEmailConfirm + model.Email);
                return View(model);
            }
        }

        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes. 
            // If a user enters incorrect codes for a specified amount of time then the user account 
            // will be locked out for a specified amount of time. 
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", InfoJoyResourceFile.MsgInvalidCode);
                    return View(model);
            }
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            //var url = AuthAPI.GetGoogleOAuthURL();
            //return Redirect(url);
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }), "9477cc35-4568-4ea1-acef-e365ef854f1d");
        }

        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }
        [AllowAnonymous]
        public async Task<ActionResult> AuthCallbackG(string returnUrl)
        {
            var result = GetUserByToken("Google");

            return null;

        }
        //private async Task<ActionResult> ReDirect(VisitorResult result, string returnUrl)
        //{
        //    return await ReDirectAsPerResult(result, returnUrl);
        //}
        private VisitorResult GetUserByToken(string provider)
        {
            var code = Request.QueryString["code"];
            var state = Request.QueryString["state"];
            AuthHelper outhHepler = new AuthHelper(provider);
            var tokenResponse = outhHepler.GetEmailIfRegistered(code);
            tokenResponse.provider = provider;
            tokenResponse.expires_time = DateTime.Now.AddSeconds(tokenResponse.expires_in);

            var visitor = IsEmailRegistered(tokenResponse.email);
            VisitorResult result = new VisitorResult();
            result = new VisitorResult
            {
                TokenResponse = tokenResponse,
                //VisitorEntity = visitor,
                state = state
            };
            if (state != "cal")
                Session.Clear();
            Session["TokenResponse"] = result.TokenResponse;
            return result;

        }

        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var userinfo = GetUserByToken("Google");
            var user = await UserManager.FindByNameAsync(userinfo.TokenResponse.email);
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            // var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            var result = await SignInManager.PasswordSignInAsync(user.UserName, user.PasswordHash, isPersistent: false, shouldLockout: false);
            switch (result)
            {
                case SignInStatus.Success:
                    //if (model.RememberMe)
                    //{
                    //    Response.Cookies["UserId"].Value = model.Email;
                    //    Response.Cookies["Pass"].Value = model.Password;
                    //    Response.Cookies["UserId"].Expires = DateTime.Now.AddDays(15);
                    //    Response.Cookies["Pass"].Expires = DateTime.Now.AddDays(15);
                    //}
                    //else if (!model.RememberMe)
                    //{
                    //    Response.Cookies["UserId"].Expires = DateTime.Now.AddDays(-1);
                    //    Response.Cookies["Pass"].Expires = DateTime.Now.AddDays(-1);
                    //}
                    //else
                    //{
                    //    FormsAuthentication.SetAuthCookie(model.Email, model.RememberMe);
                    //}
                    var dictionary1 = new Dictionary<string, string>();
                    dictionary1.Add("Email", userinfo.TokenResponse.email);
                    var jsonVal = JsonConvert.SerializeObject(dictionary1);
                    var contentVal = new StringContent(jsonVal, Encoding.UTF8, "application/json");
                    HttpResponseMessage responseV = GlobalVariable.webapiclient.PostAsync("GetUserContext", contentVal).Result;
                    if (responseV.IsSuccessStatusCode)
                    {
                        var readTask = responseV.Content.ReadAsStringAsync();
                        Session["UserContext"] = readTask;
                        var data = readTask.Result;
                        var UserContext = JsonConvert.DeserializeObject<UserDetails>(data);
                        UserContext.UserEmail = userinfo.TokenResponse.email;
                        if (UserContext.UserCurrentSubscriptionstatus == "Active" && UserContext.PayableAmountPerCycle > 0)
                        {
                            if (UserContext.PlanEndDate < DateTime.UtcNow)
                            {
                                var ZohoSubDetails = ZohoUtility.GetSubscriptionDetails(UserContext.ZohoCustomerID);
                                if (ZohoSubDetails.status.ToLower() != "live" && UserContext.PlanEndDate.Date.AddDays(15) >= DateTime.UtcNow)
                                {
                                    var plansuspended = false;
                                    var dict = new Dictionary<string, string>();
                                    dict.Add("ZohoCustomerId", ZohoSubDetails.customer_id);
                                    var jVal = JsonConvert.SerializeObject(dict);
                                    var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("SuspendPlan", conVal).Result;
                                    if (resp.IsSuccessStatusCode)
                                    {
                                        plansuspended = true;
                                    }
                                }

                                else if (ZohoSubDetails.status.ToLower() == "live" && UserContext.PlanEndDate >= DateTime.UtcNow)
                                {
                                    var trn = ZohoUtility.GetTransactionDetails(ZohoSubDetails.customer_id);
                                    var entity = new UpgradePlanEntity()
                                    {
                                        StartDate = ZohoSubDetails.last_billing_at,
                                        EndDate = ZohoSubDetails.next_billing_at,
                                        ZohoTransactionId = trn.transaction_id,
                                        ZohoAmount = trn.amount,
                                        TransactionDate = trn.date,
                                        TenantId = UserContext.TenantId.ToString(),
                                        IsInternalUser = UserContext.IsInternalUser
                                        //insert new paymentinfo
                                    };
                                    var jVal = JsonConvert.SerializeObject(entity);
                                    var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                    HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UpdatePayment", conVal).Result;
                                    if (resp.IsSuccessStatusCode)
                                    {
                                        var paymentadded = true;
                                    }

                                }
                            }
                        }
                        else if (UserContext.PayableAmountPerCycle > 0 || (UserContext.IsInternalUser && UserContext.PlanEndDate <= DateTime.UtcNow && UserContext.UserRole.ToLower() != "superadmin"))
                        {
                            var ZohoSubDetails = ZohoUtility.GetSubscriptionDetails(UserContext.ZohoCustomerID);
                            if (ZohoSubDetails.status.ToLower() == "live")
                            {
                                var entity = new UpgradePlanEntity();
                                if (!UserContext.IsInternalUser)
                                {
                                    var sub = ZohoUtility.GetTransactionDetails(ZohoSubDetails.customer_id);
                                    entity.StartDate = ZohoSubDetails.last_billing_at;
                                    entity.EndDate = ZohoSubDetails.next_billing_at;
                                    entity.ZohoTransactionId = sub.transaction_id;
                                    entity.ZohoAmount = sub.amount;
                                    entity.TransactionDate = sub.date;
                                    entity.TenantId = UserContext.TenantId.ToString();
                                    entity.ZohoPlanCode = ZohoSubDetails.name;
                                    entity.IsInternalUser = UserContext.IsInternalUser;
                                    //insert new paymentinfo
                                }
                                else
                                {
                                    entity.StartDate = DateTime.UtcNow;
                                    entity.EndDate = DateTime.UtcNow.AddMonths(1);
                                    entity.ZohoTransactionId = "0000000000";
                                    entity.ZohoAmount = 0;
                                    entity.TransactionDate = DateTime.UtcNow;
                                    entity.TenantId = UserContext.TenantId.ToString();
                                    entity.ZohoPlanCode = ZohoSubDetails.name;
                                    entity.IsInternalUser = UserContext.IsInternalUser;
                                }
                                var jVal = JsonConvert.SerializeObject(entity);
                                var conVal = new StringContent(jVal, Encoding.UTF8, "application/json");
                                HttpResponseMessage resp = GlobalVariable.webapiclient.PostAsync("UpdatePayment", conVal).Result;
                                if (resp.IsSuccessStatusCode)
                                {
                                    var paymentadded = true;
                                }
                                //upddatestatuslive
                            }
                        }
                        Session["UserContext"] = UserContext;
                        Session["UserId"] = UserContext.UserId;
                        Session["UserName"] = UserContext.UserFirstName + " " + UserContext.UserLastName;
                        Session["UserRole"] = UserContext.UserRole;
                        Session["LastLogin"] = UserContext.LastLoginDateTime;
                        Session["LastLoginUTC"] = UserContext.LastLoginDateTimeUTC;
                        Session["AvailableCredit"] = UserContext.AvailableCredit;
                        Session["UserTheme"] = UserContext.CssClassName;
                        Session["IsOwner"] = UserContext.IsOwner;
                        Session["IsPaymentSummaryEnable"] = UserContext.IsPaymentSummaryEnable;
                        Session["EnableDownload"] = UserContext.EnableDownload;
                    }
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });
                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    // ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = user.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);

            //Session["UserName"] = null;
            //Session["ImgSrc"] = null;
            //Session["Designation"] = null;
            //Session["Status"] = null;
            Session.Clear();
            Session.Abandon();



            return RedirectToAction("Login", "Account");
            //return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgErrorMessage };
            if (ModelState.IsValid)
            {
                var oldHash = PasswordHashing.HashPassword(model.OldPassword);
                var newHash = PasswordHashing.HashPassword(model.NewPassword);
                var UserContext = Session["UserContext"] as UserDetails;
                var Email = UserContext.UserEmail;
                var Userid = Guid.Parse(Session["UserId"].ToString());
                ChangePasswordEntity entity = new ChangePasswordEntity()
                {
                    NewPassword = model.NewPassword
                };

                if (model != null)
                {
                    if (model.NewPassword == model.ConfirmPassword)
                    {
                        var result = await SignInManager.PasswordSignInAsync(Email, model.OldPassword, false, shouldLockout: false);

                        if (result.ToString() == "Success")
                        {
                            if (model.NewPassword == model.OldPassword)
                            {
                                resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgPasswordOldNewValidation };
                            }
                            else
                            {
                                Dictionary<string, string> dict = new Dictionary<string, string>();
                                dict.Add("UserId", Userid.ToString());
                                dict.Add("newPassword", entity.NewPassword);
                                var json = JsonConvert.SerializeObject(dict);
                                var content = new StringContent(json, Encoding.UTF8, "application/json");
                                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ChangePassword", content).Result;
                                var res = response;
                                if (res.IsSuccessStatusCode)
                                {
                                    var readTask = res.Content.ReadAsStringAsync();
                                    Result data = JsonConvert.DeserializeObject<Result>(readTask.Result);
                                    if (data.IsValid)
                                    {
                                        resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgPasswordUpdateSuccess };
                                    }
                                    else
                                    {
                                        var errormessage = "";
                                        foreach (var messge in data.Message)
                                        {
                                            errormessage = messge + " " + errormessage;
                                        }
                                        resultJson = new { Success = "False", Message = errormessage };
                                    }
                                }

                            }
                        }
                        else
                        {
                            resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgIncorrectOldPassword };
                        }
                    }
                    else
                    {
                        resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgConfirmPassValidation };
                    }
                }
            }
            else
            {
                var errormessage = "";
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        errormessage = error.ErrorMessage + " " + errormessage;
                    }
                }
                resultJson = new { Success = "False", Message = errormessage };
            }
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            HttpResponseMessage response = GlobalVariable.webapiclient.GetAsync("Register").Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                RegisterViewModel data = JsonConvert.DeserializeObject<RegisterViewModel>(readTask.Result);
                return View(data);
            }

            return View();
        }


        [AllowAnonymous]
        public ActionResult Forgotpassword()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(model.Email);
                if (user == null)
                {
                    ViewBag.StatusMsg = InfoJoyResourceFile.MsgEmailnotExist;
                    // Don't reveal that the user does not exist or is not confirmed
                    return View();
                }
                if (!await UserManager.IsEmailConfirmedAsync(user.Id))
                {
                    ViewBag.StatusMsg = InfoJoyResourceFile.MsgEmailConfirm + model.Email;
                    // Don't reveal that the user does not exist or is not confirmed
                    return View();
                }

                // For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                // string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                // var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);		
                // await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                // return RedirectToAction("ForgotPasswordConfirmation", "Account");
                var code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                //  await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");

                var para = new ComposeMailParams()
                {
                    UserEmailId = ConfigurationManager.AppSettings["email"],
                    //Body= "<div style='text - align: center'>< h3 style = 'font-size: 1.75rem; margin-bottom: 0.5rem; font-weight: 500; line-height: 1.2;' > Reset your InfoJoy password </ h3 >< p style = 'margin-top: 0px; margin-bottom: 1rem;' > Click the button to reset your password.</ p >< a href = "+ callbackUrl + "style = 'display: inline-block; font-weight: 400; text-align: center; vertical-align: middle; user-select: none; font-size: 1rem; line-height: 1.5; border-width: 1px; border-style: solid; border-image: initial; padding: 0.375rem 0.75rem; border-radius: 0.25rem; transition: color 0.15s ease-in-out 0s, background-color 0.15s ease-in-out 0s, border-color 0.15s ease-in-out 0s, box-shadow 0.15s ease-in-out 0s; color: #fff; background-color: #389af0; border-color: #389af0; cursor:pointer;' > Reset your password</ a ></ div > ",
                    Body = InfoJoyResourceFile.EmailTemplateResetPassword.Replace("{0}", callbackUrl),
                    //Body = "Please " + "<a href =\"" + callbackUrl + "\"> Click here </a>"+ "to reset your password.",
                    Subject = "Reset password",
                    MailTo = user.Email,
                };

                try
                {
                    Mail.SendMail(para, para.UserEmailId);
                }
                catch (Exception ex)
                {
                    return View(model);
                }
                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            var Uid = TempData["queryuserId"].ToString();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            //var user = await UserManager.FindByNameAsync(model.Email);
            //if (user == null)
            //{
            //    // Don't reveal that the user does not exist
            //    return RedirectToAction("ResetPasswordConfirmation", "Account");
            //}
            var result = await UserManager.ResetPasswordAsync(Uid, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            AddErrors(result);
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult RegistrationConfirmation()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult IsEmailRegistered(string Email)
        {
            LoginViewModel model = new LoginViewModel();
            model.Email = Email;

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            //var Resp= IRestAPICall.RestCall(model, "IsEmailRegistered");
            var Usercontext = new UserContextEntity();
            //Usercontext = JsonConvert.DeserializeObject<UserContextEntity>(Resp.Content);

            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("IsEmailRegistered", content).Result;
            var res = response;
            if (res.IsSuccessStatusCode)
            {
                var readTask = res.Content.ReadAsStringAsync();
                Usercontext = JsonConvert.DeserializeObject<UserContextEntity>(readTask.Result);
                if (!Usercontext.IsEmailExist)
                {

                    return Json(false);
                }
            }
            else
            {
                return Json(true);
            }


            return Json(true);
        }
        [AllowAnonymous]
        public ActionResult RegistrationComplete()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            TempData["queryuserId"] = Request.QueryString["userId"];
            return code == null ? View("Error") : View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var file = Directory.GetFiles(Server.MapPath(Url.Content("~/Content/img")));
                model.url = Request.Url.Scheme;
                model.Host = Request.Url.Host;
                model.port = Request.Url.Port;
                model.image = file;
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("RegisterTenant", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    var readTask = response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<RegistrationCompleteEntity>(readTask.Result);
                    if (String.IsNullOrEmpty(result.HostedPageLink))
                    {
                        LoginViewModel data = new LoginViewModel();
                        data.Email = model.Email;
                        var json2 = JsonConvert.SerializeObject(data);
                        var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
                        HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("GetUserContext", content2).Result;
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
                            MailTo = model.Email,
                            Subject = "Welcome To Infojoy : Account Created"
                        };

                        Mail.SendMail(mailParam, mailParam.UserEmailId);
                        // return View("RegistrationComplete", model);
                        return Json(result);
                    }
                    else
                        return Json(result);
                }
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }
            return View(model);
        }



        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId)
        {
            if (String.IsNullOrEmpty(userId))
                return View("Error");
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", userId);
            var json = JsonConvert.SerializeObject(dict);
            //HttpClient webapiclient = new HttpClient();
            //var BaseUri = WebConfigurationManager.AppSettings["ApiBaseAddress"];
            //webapiclient.BaseAddress = new Uri("BaseUri");
            //webapiclient.DefaultRequestHeaders.Clear();
            //webapiclient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ConfirmEmail", content).Result;
            var res = response;
            Result result = new Result();

            if (res.IsSuccessStatusCode)
            {
                var readtask = res.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<Result>(readtask.Result);
            }
            var userIdDecrypted = AFUtility.UtilityService.Dycrypt(userId);
            //var app = BusinessFactory.CreateAccountManagerBL();

            //var result = app.ConfirmEmail(userId);
            if (result.IsValid)
            {
                //r email = await UserManager.GetEmailAsync(userId);

                var BaseUri = ConfigurationManager.AppSettings["WebAppBaseAddress"];
                return Redirect(BaseUri + "Account/RegistrationConfirmation");
                // return RedirectToAction("RegistrationConfirmation", "Account");
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }

        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }
        class VisitorResult
        {
            public TokenResponse TokenResponse { get; set; }
            // public VisitorEntity VisitorEntity { get; set; }
            public string state { get; set; }
            public bool IsApproved { get; set; }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                var Role = Session["UserRole"].ToString();
                if (Role.Equals("SuperAdmin"))
                {
                    return RedirectToAction("DashboardView", "Dashboard");
                }
                else
                {
                    return RedirectToAction("UserDashboardView", "DashboardUser");
                }
            }
        }


        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion
    }
}