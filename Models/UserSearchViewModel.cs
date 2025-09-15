using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    [DataContract]
    public class UserSearchViewModel
    {
        [DataMember]
        public List<string> SeniorityLevelList { get; set; }
        [DataMember]
        public List<string> EmployeesSizeRange { get; set; }
        [DataMember]
        public List<string> RevenueRange { get; set; }
        [DataMember]
        public List<string> CountryList { get; set; }
        [DataMember] 
        public List<string> IndustryList { get; set; }
        [DataMember] 
        public List<string> DepartmentList { get; set; }

        public UserSearchViewModel()
        {
           
            headers = new List<UserContactViewModel>();
            filters = new UserSearchModel();
            AccountFilters = new UserSearchModel();
        }
        [DataMember]
        public List<UserContactViewModel> headers { get; set; }
        [DataMember] 
        public UserSearchModel filters { get; set; }
        [DataMember] 
        public string PerCompanyContact { get; set; }
        [DataMember] 
        public ContactSearchParamEntity contactsearchparam { get; set; }
        [DataMember] 
        public int SearchCount { get; set; }
        [DataMember] 
        public string totalsearches { get; set; }
        [DataMember]
        public int currentpagesize { get; set; }
        [DataMember] 
        public string PaginationStr { get; set; }
        [DataMember] 
        public UserSearchModel AccountFilters { get; set; }

        [DataMember] 
        public AccountSearchParam accountparam { get; set; }

        [DataMember] 
        public string IsAccount { get; set; }
        [DataMember] 
        public List<SuppressionListEntity> SuppListWithCount { get; set; }
        [DataMember] 
        public List<SuppressionListEntity> SuppressionDetails { get; set; }
        [DataMember] 
        public List<UserListEntity> UserLists { get; set; }
        [DataMember] 
        public bool IsChecked { get; set; }
        [DataMember] 
        public bool IsMinus { get; set; }
        [DataMember] 
        public List<Guid> UncheckedIds { get; set; }
        [DataMember] 
        public string DownloadCountLimit { get; set; }
    }
}