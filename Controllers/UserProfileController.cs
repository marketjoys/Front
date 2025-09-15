using InfoJoy.WebUI.Models;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using InfoJoy.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Configuration;
using InfoJoy.CommonUtility;
using Architecture.Foundation.UtilityServices;
//using Microsoft.AspNetCore.http;

namespace InfoJoy.WebUI.Controllers
{
    [SessionTimeOut]
    public class UserProfileController : Controller
    {
        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
        // GET: UserProfile        
        public ActionResult UserProfile()
        {

            //Session["UserTheme"]="Dark.css";
            //var ok = Session["UserTheme"];
            //ViewBag.Theme = ok;
            var SaveProfile = "";
            if (Session["IsAfterSaveProfile"] != null)
            {
                SaveProfile = Session["IsAfterSaveProfile"].ToString();
                Session["IsAfterSaveProfile"] = null;
            }
            var UserContext = Session["UserContext"] as UserDetails;
            var UserID = Session["UserId"].ToString();
            var Email = UserContext.UserEmail;
            var dict = new Dictionary<string, string>();
            dict.Add("UserID", UserID);
            dict.Add("Email", Email);

            var json = JsonConvert.SerializeObject(UserContext);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = GlobalVariable.webapiclient.PostAsync("UserProfileAdmin", content).Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                var model = readTask.Result;
                var FixApiString = FixApiResponseString(model);
                UserProfileDetailsModel data = JsonConvert.DeserializeObject<UserProfileDetailsModel>(FixApiString);
                var base64 = Convert.ToBase64String(data.Image);
                data.IsAfterSaveProfile = SaveProfile;
                var imgsrc = string.Format("data:image/jpg;base64,{0}", base64);
                data.ImgSrc = imgsrc;
                //data.State = data.City+" "+  data.State + " " + data.Country;
                return View(data);
            }
            return View();
        }
        public void CreateSchedulerForIndexer()
        {
            HttpResponseMessage response = GlobalVariable.webapiclient.GetAsync("CreateSchedulerForIndexer").Result;
            var result = response;

        }
        [HttpGet]

        // GET: UserProfile        
        public ActionResult GetCustomerReportDashboard()
        {

            HttpResponseMessage response = GlobalVariable.webapiclient.GetAsync("GetCustomerReportDashboard").Result;
            var result = response;
            if (result.IsSuccessStatusCode)
            {
                var readTask = result.Content.ReadAsStringAsync();
                CustomerPaymentSummaryViewModel data = JsonConvert.DeserializeObject<CustomerPaymentSummaryViewModel>(readTask.Result);
                return View(data);
            }
            else
            {
                return RedirectToAction("Error", "Error");
            }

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
        private string FixApiResponseString(string input)
        {
            input = input.Replace("\\", string.Empty);
            input = input.Trim('"');
            return input;
        }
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
                        errormessage = messge + " " + errormessage;
                    }
                    resultJson = new { Success = "False", Message = errormessage };
                }
            }

            return Json(resultJson, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult UploadProfilePic(HttpPostedFileBase Image)
        {
            var UserProfileId = Session["UserProfileID"];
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

    }

}