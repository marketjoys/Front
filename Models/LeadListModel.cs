using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoJoy.WebUI.Models
{
    public class LeadListModel
    {
        public Guid LeadListId { get; set; }
        public string ListName { get; set; }
        public string CreatedBy { get; set; }
        public int ListCount { get; set; }
        public bool IsLeadList { get; set; }

    }
}
