using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InfoJoy.Data;

namespace InfoJoy.WebUI.Models
{
    public class ExtensionContactViewModel
    {
        public List<UserListEntity> MyList { get; set; }
        public ExtensionContactViewModel()
        {
            MyList = new List<UserListEntity>();
        }

        public List<KeyValuePair<string, string>> MyListDict { get; set; }
        public Guid LeadProfileID { get; set; }
        public Guid CompanyID { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string EmployeeLinkedIn { get; set; }
        public string DirectPhone { get; set; }
        public string Department { get; set; }
        public string EmployeeFacebook { get; set; }
        public string EmployeeTwitter { get; set; }
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public string CompanyURL { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string EmployeeSize { get; set; }
        public string TimeZone { get; set; }
        public string SubIndustry { get; set; }
        public string IndustryType { get; set; }
        public string CompanyLinkedin { get; set; }
        public string CompanyFacebook { get; set; }
        public string Companytwitter { get; set; }
        public string SIC_code { get; set; }
        public string Revenue { get; set; }
        public string About { get; set; }
        public string Extension { get; set; }
        public string RegionCode { get; set; }
        public string Technology { get; set; }
        public string Keywords { get; set; }
        public int SearchCount { get; set; }
        public bool IsChecked { get; set; }
        public string SeniorityLevel { get; set; }
        public string RevenueRange { get; set; }
        public string EmployeeSizeRange { get; set; }
    }
}