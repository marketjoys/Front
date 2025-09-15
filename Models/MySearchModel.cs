using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MySearchModel
    {
        public string SearchID { get; set; }
        public string SearchName { get; set; }  
        public int SearchCount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string SearchParam { get; set; }
        public string CreatedOnUTC { get; set; }
        public string UserId { get; set; }

    }
}