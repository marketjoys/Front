using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class UserProfileDetailsModel
    {
        

        public UserProfileDetailsModel()
        {
            Countries = new Dictionary<int, string>();
            listOfUsers = new List<SubUserInfoModel>();
        }
        public int userlimit { get; set; }
        public int availablecredit { get; set; }
        public string userrole { get; set; }
        public byte[] Image { get; set; }
        public string ImgSrc { get; set; }
        public string UserProfileId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IsAfterAddingUser { get; set; }
        public string IsAfterSaveProfile { get; set; }
        public string Emailid { get; set; }
        public string ContactNo { get; set; }
        public string subscriptionname { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public bool IsOwner { get; set; }
        public Dictionary<int, string> Countries { get; set; }
        public List<SubUserInfoModel> listOfUsers { get; set; }
        public List<ThemeMasterEntity> Themes { get; set; }
        public Dictionary<string,string> TimeZones { get; set; }
        public string TimeZoneId { get; set; }
        
    }
}