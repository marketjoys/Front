using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class UserListModel
    {
        public Guid ListId { get; set; }
        public string ListName { get; set; }
        public string CreatedBy { get; set; }
        public int ListCount { get; set; }
        public bool IsLeadList { get; set; }
    }
}