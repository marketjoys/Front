using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class StatusModel
    {
        public int RecordCount { get; set; }
        public double Size { get; set; }
        public string FileName { get; set; }
        public float Percentage { get; set; }
        public string UploadType { get; set; }

    }
}