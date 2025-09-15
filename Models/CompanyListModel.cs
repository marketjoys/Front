using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class CompanyListModel
    {
        public Guid CompanyListID { get; set; }
        public string ListName { get; set; }
        public int ListCount { get; set; }
        public string CreatedBy { get; set; }
    }
}