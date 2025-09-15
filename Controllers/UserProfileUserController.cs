using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using InfoJoy.WebUI.Models;

using InfoJoy.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Configuration;
using InfoJoy.CommonUtility;
using Architecture.Foundation.UtilityServices;
using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;
using System.IO;

namespace InfoJoy.WebUI.Controllers
{
    [Authorize]
    [SessionTimeOut]
    public class UserProfileUserController : Controller
    {
        // GET: UserProfileUser

        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        // GET: UserProfile        
        public ActionResult UserProfile()
        {

            var AddUser = ""; var SaveProfile = "";
            if (Session["IsAfterAddingUser"] != null)
            {
                AddUser = Session["IsAfterAddingUser"].ToString();
                Session["IsAfterAddingUser"] = null;
            }
            if (Session["IsAfterSaveProfile"] != null)
            {
                SaveProfile = Session["IsAfterSaveProfile"].ToString();
                Session["IsAfterSaveProfile"] = null;
            }
            var UserContext = Session["UserContext"] as UserDetails;
            //var UserID = Session["UserId"].ToString();
            var file = Directory.GetFiles(Server.MapPath(Url.Content("~/Content/img")));
            UserContext.file = file;
            //var Email = UserContext.UserEmail;
            //var dict = new Dictionary<string, string>();
            //dict.Add("UserID", UserID);
            //dict.Add("Email", Email);
            var json = JsonConvert.SerializeObject(UserContext);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserProfile", content).Result;

            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                var FixApiString = FixApiResponseString(model);
                UserProfileDetailsModel data = JsonConvert.DeserializeObject<UserProfileDetailsModel>(FixApiString);
                //var base64 = Convert.ToBase64String(data.Image);
                //var imgsrc = string.Format("data:image/jpg;base64,{0}", base64);
                //data.ImgSrc = imgsrc;
                data.IsAfterAddingUser = AddUser;
                data.IsAfterSaveProfile = SaveProfile;
                data.availablecredit = UserContext.AvailableCredit;
                data.subscriptionname = UserContext.UserPlanName;
                data.userrole = UserContext.UserRole;
                return View(data);
            }
            return View();
        }
        private string FixApiResponseString(string input)
        {
            input = input.Replace("\\", string.Empty);
            input = input.Trim('"');
            return input;
        }
        [HttpPost]
        public ActionResult UpdateTheme(UserThemeDetails Userdetail)
        {
            var UserID = Session["UserId"].ToString();
            Session["UserTheme"] = Userdetail.ThemeClass;
            Userdetail.UserId = UserID;
            var json = JsonConvert.SerializeObject(Userdetail);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UpdateTheme", content).Result;
            var result = response;

            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var modelResult = readTask.Result;
                var FixApiString = FixApiResponseString(modelResult);
                Result res = JsonConvert.DeserializeObject<Result>(FixApiString);
                if (res.IsValid)
                {
                    return Json("true");
                }
                else
                {
                    return Json("false");
                }

            }
            else
            {
                return Json("false");
            }

        }

        [SessionTimeOut]
        [HttpPost]
        public ActionResult SaveProfileData(UserProfileDetailsModel model)
        {
            var UserContext = Session["UserContext"] as UserDetails;
            model.UserProfileId = UserContext.UserProfileId.ToString();
            var json = JsonConvert.SerializeObject(model);
            var resultJson = new { Success = "False", Message = "Error Message" };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("SaveProfileData", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                UserContext.TimeZoneId = model.TimeZoneId;
                Session["UserContext"] = UserContext;
                var readTask = result.Content.ReadAsStringAsync();
                var modelResult = readTask.Result;
                var FixApiString = FixApiResponseString(modelResult);
                Result data = JsonConvert.DeserializeObject<Result>(FixApiString);
                if (data.IsValid)
                {
                    var LastLoginUtc = Session["LastLoginUTC"];
                    TimeZoneInfo timezone = TimeZoneInfo.FindSystemTimeZoneById(UserContext.TimeZoneId);
                    var time = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(LastLoginUtc), timezone).ToString();
                    Session["LastLogin"] = time;
                    Session["IsAfterSaveProfile"] = true;
                    Session["UserName"] = model.FirstName + " " + model.LastName;
                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgInfoAddedSuccessfully };
                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in data.Message)
                    {
                        errormessage = messge + "; " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
            }

            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult UploadProfilePic(HttpPostedFileBase Image)
        {
            var resultJson = new { Success = "False", Message = "Error Message" };
            var file = Request.Files[0];
            // UserProfileDetailsModel userProfileDetails = new UserProfileDetailsModel();
            if (file.FileName.ToLower().EndsWith(".jpeg") || file.FileName.ToLower().EndsWith(".jpg") || file.FileName.ToLower().EndsWith(".png"))
            {
                if (file != null && file.ContentLength > 0)
                {
                    //var json = JsonConvert.SerializeObject(Image);
                    Dictionary<string, byte[]> dict = new Dictionary<string, byte[]>();
                    var ImageBytes = new byte[Image.ContentLength];
                    Image.InputStream.Read(ImageBytes, 0, Image.ContentLength);

                    dict.Add("Image", ImageBytes);
                    var json = JsonConvert.SerializeObject(dict);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UploadProfilePic", content).Result;
                    var result = response;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        var modelResult = readTask.Result;
                        Result data = JsonConvert.DeserializeObject<Result>(modelResult);
                        if (data.IsValid)
                        {
                            resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgInfoAddedSuccessfully };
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
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        [TenantRole]
        [SessionTimeOut]
        [HttpPost]
        public ActionResult DeleteUser(string Email)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("Email", Email);
            var json = JsonConvert.SerializeObject(dict);
            var resultJson = new { Success = "False", Message = "Error Message" };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("DeleteUser", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var modelResult = readTask.Result;
                Result res = JsonConvert.DeserializeObject<Result>(modelResult);
                if (res.IsValid)
                {
                    Session["IsAfterAddingUser"] = true;

                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgUserDeletedSuccess };
                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in res.Message)
                    {
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
            }
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        [TenantRole]
        [HttpPost]
        public ActionResult AddUser(AddUserModel model)
        {
            var resultJson = new { Success = "False", Message = "Error Message" };
            if (ModelState.IsValid)
            {
                var Role = Session["UserRole"].ToString();
                if (Role.Equals("Admin"))
                {

                    var UserContext = Session["UserContext"] as UserDetails;
                    var file = Directory.GetFiles(Server.MapPath(Url.Content("~/Content/img")));
                    model.image = file;
                    model.tenantid = UserContext.TenantId.ToString();
                    model.UserProfileid = UserContext.UserProfileId.ToString();

                    var json = JsonConvert.SerializeObject(model);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("AddUser", content).Result;
                    var result = response;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsStringAsync();
                        var modelResult = readTask.Result;
                        Result res = JsonConvert.DeserializeObject<Result>(modelResult);
                        if (res.IsValid)
                        {
                            LoginViewModel data = new LoginViewModel();
                            data.Email = model.Email;
                            var json2 = JsonConvert.SerializeObject(data);
                            var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
                            HttpResponseMessage response2 = GlobalVariable.webapiclient.PostAsync("GetUserId", content2).Result;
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
                            Session["IsAfterAddingUser"] = true;
                            resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgUserAddedSuccess };
                        }
                        else
                        {
                            var errormessage = "";
                            foreach (var messge in res.Message)
                            {
                                errormessage = messge + " " + errormessage;
                            }
                            resultJson = new { Success = "False", Message = errormessage };
                        }
                    }

                    return Json(resultJson, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return RedirectToActionPermanent("AccessDenied", "Error");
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
                return Json(resultJson, JsonRequestBehavior.AllowGet);
            }
        }
        [TenantRole]
        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordModel model)
        {
            var resultJson = new { Success = "False", Message = "Error Message" };
            if (ModelState.IsValid)
            {

                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("ResetPassword", content).Result;
                var result = response;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    var modelResult = readTask.Result;
                    Result res = JsonConvert.DeserializeObject<Result>(modelResult);
                    if (res.IsValid)
                    {
                        resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgPasswordChangedSuccess };
                        var mailParam = new ComposeMailParams()
                        {
                            UserEmailId = ConfigurationManager.AppSettings["email"],
                            Body = "Hi, <br/><p>Your password has been changed successfully!</p>" +
                                   "<p>Please find below details.</p>" +
                                   "<p>User Name:" + model.Email + "<br/>" +
                                   "Password:" + model.Password + "<br/>" +
                                   "<br/><p> Thanks & Regards,<br/>Team Infojoy</p>",
                            MailTo = model.Email,
                            Subject = "Password changed!"
                        };
                        Mail.SendMail(mailParam, mailParam.UserEmailId);
                        Session["IsAfterAddingUser"] = true;
                        var UserContext = Session["UserContext"] as UserDetails;
                        mailParam.MailTo = UserContext.UserEmail;
                        Mail.SendMail(mailParam, mailParam.UserEmailId);
                    }
                    else
                    {
                        var errormessage = "";
                        foreach (var messge in res.Message)
                        {
                            errormessage = messge + " " + errormessage;
                        }
                        resultJson = new { Success = "False", Message = errormessage };
                    }
                }

                return Json(resultJson, JsonRequestBehavior.AllowGet);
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
                return Json(resultJson, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> MakeAdmin(string Email, string VerifyEmail, string Password)
        {
            var resultJson = new { Success = "False", Message = "Error Message" };
            var PasswordVerification = await SignInManager.PasswordSignInAsync(VerifyEmail, Password, false, shouldLockout: false);
            switch (PasswordVerification)
            {
                case SignInStatus.Success:

                    var dict = new Dictionary<string, string>();
                    dict.Add("Email", Email);
                    var json = JsonConvert.SerializeObject(dict);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("MakeAdmin", content).Result;
                    var result = response;
                    if (result.IsSuccessStatusCode)
                    {
                        Session["IsAfterAddingUser"] = true;
                        resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgGrantedAdminRights };
                        return Json(resultJson, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgError };
                        return Json(resultJson, JsonRequestBehavior.AllowGet);

                    }

                case SignInStatus.Failure:

                    resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgIncorrectPassword };
                    return Json(resultJson, JsonRequestBehavior.AllowGet);
            }
            resultJson = new { Success = "False", Message = "" };
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> TransferOwnership(string Email, string VerifyEmail, string Password, string RoleName)
        {
            var resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgErrorMessage };
            var PasswordVerification = await SignInManager.PasswordSignInAsync(VerifyEmail, Password, false, shouldLockout: false);
            switch (PasswordVerification)
            {
                case SignInStatus.Success:
                    var UserContext = Session["UserContext"] as UserDetails;
                    var dict = new Dictionary<string, string>();
                    dict.Add("Email", Email);
                    dict.Add("RoleName", RoleName);
                    dict.Add("userid", UserContext.UserId.ToString());
                    var json = JsonConvert.SerializeObject(dict);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("TransferOwnership", content).Result;
                    var result = response;
                    if (result.IsSuccessStatusCode)
                    {
                        var User = Session["UserContext"] as UserDetails;
                        var bit = ZohoUtility.UpdateCustomerEmail(User.ZohoCustomerID, Email);
                        Session["IsAfterAddingUser"] = true;
                        Session["IsOwner"] = false;
                        resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgTransferOwnershipSuccess };
                        return Json(resultJson, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        resultJson = new { Success = "False", Message = "Error" };
                        return Json(resultJson, JsonRequestBehavior.AllowGet);

                    }

                case SignInStatus.Failure:

                    resultJson = new { Success = "False", Message = InfoJoyResourceFile.MsgIncorrectPassword };
                    return Json(resultJson, JsonRequestBehavior.AllowGet);
            }
            resultJson = new { Success = "False", Message = "" };
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        public ActionResult RevokeOwnership(string Email)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("Email", Email);
            var json = JsonConvert.SerializeObject(dict);
            var resultJson = new { Success = "False", Message = "Error Message" };
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("RevokeOwnership", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var modelResult = readTask.Result;
                Result res = JsonConvert.DeserializeObject<Result>(modelResult);
                if (res.IsValid)
                {
                    Session["IsAfterAddingUser"] = true;
                    resultJson = new { Success = "True", Message = InfoJoyResourceFile.MsgRevokeAdminRights };
                }
                else
                {
                    var errormessage = "";
                    foreach (var messge in res.Message)
                    {
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
            }
            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }
        private ApplicationSignInManager _signInManager;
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
    }
}
