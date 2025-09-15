using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ClientInfoModel
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CompanyName { get; set; }
        public Guid TenantId { get; set; }
        public string SubscriptionName { get; set; }
        public string ValidityStartFrom { get; set; }
        public string ValidityEndOn { get; set; }
        public bool IsActiveUser { get; set; }
        public int ReceiptCredit { get; set; }
        public string SubscriptionStatus { get; set; }


    }
}