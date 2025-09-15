using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class DownloadMyListModel
    {
        public Guid ListID { get; set; }
        public Guid CreatedBy { get; set; }
        public string ListName { get; set; }
        public UserDetails usercontext { get; set; }
    }
}