using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class UserDashboardModel
    {
        public UserDashboardModel()
        {
            dummycontacts = new List<UserContactProfileEntity>();
            dummyaccounts = new List<UserContactProfileEntity>();
        }
        public Int32 MonthlyContactsDownload { get; set; }
        public Int32 MonthlyAccountsDownload { get; set; }
        public Int32 TotalContactsDownload { get; set; }
        public Int32 TotalAccountsDownload { get; set; }
        public List<UserContactProfileEntity> dummycontacts { get; set; }
        public List<UserContactProfileEntity> dummyaccounts { get; set; }
    }
}