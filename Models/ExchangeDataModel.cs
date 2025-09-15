using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ExchangeDataModel
    {
        public Guid ExchangeDataID { get; set; }
        public bool IsCreditGiven { get; set; }
        public string ExchangeDataName { get; set; }
        public Int32 RecordCount { get; set; }
        public Int32 ValidCount { get; set; }
        public Int32 InValidCount { get; set; }
        public Int32 DuplicateCount { get; set; }
        public DateTime UploadOnUTC { get; set; }
        public Int32 CreditScore { get; set; }
        public string AzureStorageLink { get; set; }
        public bool IsFileGenerated { get; set; }
       
    }
}