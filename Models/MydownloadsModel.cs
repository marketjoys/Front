using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MydownloadsModel
    {
        public string DownloadName { get; set; }
        public int DownloadCount { get; set; }
        public string AzureStorageLink { get; set; }
        public string CreatedBy { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string MyDownloadsID { get; set; }
        public string CreatedOnUTC { get; set; }

    }
}