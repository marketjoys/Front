using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class FileHistoryModel
    {
        public string FileUploadType { get; set; }
        public string FileName { get; set; }
        public double FileSize { get; set; }
        //public DateTime DateAndTime { get; set; }
        public string DateAndTime { get; set; }
        public string Status { get; set; }
        public int RecordCount { get; set; }
        public Guid FileId { get; set; }
    }
}