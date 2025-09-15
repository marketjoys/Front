using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InfoJoy.Data;

namespace InfoJoy.WebUI.Models
{
    public class SearchViewModel
    {
        // public Dictionary<int,string> SeniorityLevelList { get; set; }
        //public List<string> SeniorityLevelList { get; set; }
        //public List<string> EmployeesSizeRange { get; set; }
        //public List<string> RevenueRange { get; set; }
        public List<string> SeniorityLevelList { get; set; }
        public List<string> EmployeesSizeRange { get; set; }
        public List<string> RevenueRange { get; set; }
        public List<string> CountryList { get; set; }
        public List<string> IndustryList { get; set; }
        public List<string> DepartmentList { get; set; }
        public SearchViewModel()
        {
            headers = new List<ContactsViewModel>();
        }
        public List<ContactsViewModel> headers { get; set; }

        public string PerCompanyContact { get; set; }

        public ContactSearchParamEntity ContactSearchParam { get; set; }
        public AccountSearchParam accountsearchparam { get; set; }

        public int SearchCount { get; set; }
        public string PaginationStr { get; set; }
        public string DownloadCountLimit { get; set; }
        public bool IsChecked { get; set; }
        public bool IsMinus { get; set; }
        public List<Guid> UncheckedIds { get; set; }




    }
}