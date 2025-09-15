using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class FileDetailsUploadModel
    {
        public Int32 InvalidCount { get; set; }
        public Int32 DuplicateCount { get; set; }
        public Int32 UniqueCount { get; set; }
        public Int32 TotalCount { get; set; }
    }
}