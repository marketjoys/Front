
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class UploadFileModel
    {
        public UploadFileModel()
        {
            Headerslist = new Dictionary<string, string>();
        }
        public Dictionary<Guid, string> LeadLists { get; set; }
        public DataTable dt { get; set; }
        public List<Header> headers { get; set; }
        // Rest of model detail
        public List<StatusModel> Status { get; set; }
        public List<ExchangeFileDetailsModel> exchangefile { get; set; }
        public Dictionary<string, string> Headerslist { get; set; }

        //[AFGuidValidator(typeof(string), "ID", new[] { ValidateOperations.Add})]
        public string FileUploadId { get; set; }
        public string UploadType { get; set; }
        public string FileName { get; set; }
        public int Size { get; set; }
        public int RecordCount { get; set; }  

    }
}