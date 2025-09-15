using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    [Serializable]
    public class UserSearchModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string[] Title { get; set; }
        public string[] SeniorityLevel { get; set; }
        public string[] CompanyName { get; set; }
        public string CompanyUrl { get; set; }
        public string[] EmployeeSize { get; set; }
        public string[] EmployeeDepartment { get; set; }
        //public string PerCompanyContact { get; set; }
        public string[] IndustryType { get; set; }
        public string[] SubIndustry { get; set; }
        public string Keyword { get; set; }
        public string[] Keywords { get; set; }
        public string[] City { get; set; }
        public string[] State { get; set; }
        public string[] Country { get; set; }
        public string[] Revenue { get; set; }
        public string[] Technology { get; set; }
        public bool HasLinkedIn { get; set; }
        public bool HasDirectPhone { get; set; }
        public bool IsContactExcludeDownload { get; set; }
        public bool IsEmailSuppression { get; set; }
        public bool IsDomainSuppression { get; set; }
        public string[] EmailSuppressionList { get; set; }
        public string[] DomainSuppressionList { get; set; }
        public string[] SuppressionList { get; set; }
        public string[] ZipCode { get; set; }
        public string ExcludeString { get; set; }
        public string[] SicCode { get; set; }   
       
        public bool IsAccountExcludeDownload { get; set; }
        public bool IsIndustryExclude { get; set; }
        public bool IsSubIndustryExclude { get; set; }
        public bool IsKeywordExclude { get; set; }
        public string IsSearch { get; set; }
        public string CreatedBy { get; set; }



    }
}