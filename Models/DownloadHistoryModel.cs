using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class DownloadHistoryLeadModel
    {
        public string FileName { get; set; }
        public string CreatedOn { get; set; }
        public Int32 DownloadCount { get; set; }   
        public Guid FileId { get; set; }
    }
    public class DownloadHistoryCompanyModel
    {
        public string FileName { get; set; }
        public string CreatedOn { get; set; }
        public Int32 DownloadCount { get; set; }
        public Guid FileId { get; set; }

    }
}