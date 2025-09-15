using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ExchangeFileDetailsModel
    {
        public Int32 InvalidCount { get; set; }
        public Int32 ValidCount { get; set; }
        public Int32 Total { get; set; }

        public string FileId { get; set; }
        public string FileSize { get; set; }
        public string FileName { get; set; }
        public float Percentage { get; set; }
    }
}