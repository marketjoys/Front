using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class GetUploadHistoryDate
    {
        public string startdate { get; set; }
        public string enddate { get; set; }
        public string UserId { get; set; }
        public string FileType { get; set; }
        public string TimeZoneId { get; set; }
    }
}