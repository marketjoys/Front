using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MyListModel
    {
        public string ListName { get; set; }
        public string ListId { get; set; }
        public string CreatedBy { get; set; }
        public int AvailableCredit { get; set; }
        public string TenantID { get; set; }
        public List<Guid> CheckedIds { get; set; }
        public List<Guid>  UncheckIds { get; set; }
        public int totalcount { get; set; }

        public ContactSearchParamEntity searchparam { get; set; }
        public AccountSearchParam accountsearchparam { get; set; }

    }
}