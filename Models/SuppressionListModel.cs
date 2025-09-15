using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SuppressionListModel
    {
        public Dictionary<Guid, string> SuppListName { get; set; }

        public Dictionary<Guid, string> DomainSuppListName { get; set; }
        public List<SuppressionListEntity> SuppListWithCount { get; set; }   
        public List<SuppressionDetailModel> Details { get; set; }
        public SuppressionListModel(){
            Details = new List<SuppressionDetailModel>();
            }
        public string ListID { get; set; }
        //public Guid DomainFileID { get; set; }
    }
}