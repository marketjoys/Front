using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class FileHistoryListModel
    {
        public FileHistoryListModel()
        {
            fileHistories = new List<FileHistoryModel>();
        }
        public List<FileHistoryModel> fileHistories { get; set; }
    }
}