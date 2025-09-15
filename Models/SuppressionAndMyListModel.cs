using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SuppressionAndMyListModel
    {
        public List<string> emailordomain { get; set; }
        public string listid { get; set; }
        public string suppressionid { get; set; }
    }
}