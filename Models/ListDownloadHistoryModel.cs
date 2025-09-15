using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ListDownloadHistoryModel
    {
        public ListDownloadHistoryModel()
        {
            downloadHistoryLeadModels = new List<DownloadHistoryLeadModel>();
            downloadHistoryCompanyModels = new List<DownloadHistoryCompanyModel>();
        }
        public List<DownloadHistoryLeadModel> downloadHistoryLeadModels { get; set; }
        public List<DownloadHistoryCompanyModel> downloadHistoryCompanyModels { get; set; }
    }
}