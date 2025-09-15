using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SubscriptionDetailsModel
    {
        public string SubscriptionName { get; set; }
        public bool IsDefaultUserPlan { get; set; }
        public bool IsSuperAdminPlan { get; set; }
        public Int32 Price { get; set; }
        public Int32 ViewLimit { get; set; }
        public Int32 DownloadLimit { get; set; }
        public Int32 UsersLimit { get; set; }
        public bool IsListManagement { get; set; }
        public bool IsEmailAddress { get; set; }
        public bool IsCSVExport { get; set; }
        public Int32 SearchResultLimit { get; set; }
        public bool IsSaveSearch { get; set; }
        public bool IsDirectDials { get; set; }
        public bool IsCRMIntegration { get; set; }
    }
}