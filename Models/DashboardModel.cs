using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class DashboardModel
    {
        public Int32 TotalCountAccounts { get; set; }
        public Int32 TotalCountContacts { get; set; }
        public Int32 RecentCountAccounts { get; set; }
        public Int32 RecentCountContacts { get; set; }
       // public HttpContent response { get; set; }
    }
}