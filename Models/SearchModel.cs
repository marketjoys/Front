using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    [Serializable]
    public class SearchModel
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string[] Title { get; set; }
        public string[] SeniorityLevel { get; set; }
        public string [] CompanyName { get; set; }
        public string CompanyUrl { get; set; }
        public string [] EmployeeSize { get; set; }
        public string[] EmployeeDepartment { get; set; }
        public string PerCompanyContact { get; set; }
        public string UserId { get; set; }
        public string[] IndustryType { get; set; }
        public string[] SubIndustry { get; set; }
        public string Keyword { get; set; }
        public string[] Keywords { get; set; }
        public string[] City { get; set; }
        public string[] State { get; set; }
        public string[] Country { get; set; }
        public string[] Revenue { get; set; }
        public string [] Technology { get; set; }
        public bool HasLinkedIn { get; set; }
        public bool HasDirectPhone { get; set; }
        public bool CompanyUrlToggle { get; set; }
        public string[] ZipCode { get; set; }
        public string ExcludeString { get; set; }
        public string[] SicCode { get; set; }
    }
}