using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ListExchangeDataModel
    {
        public ListExchangeDataModel()
        {
            exchangeDataModel = new List<ExchangeDataModel>();
            Subscriptions = new List<SubscriptionDetailsModel>();
        }
        public List<ExchangeDataModel> exchangeDataModel { get; set; }
        public List<SubscriptionDetailsModel> Subscriptions { get; set; }        
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CompanyName { get; set; }
        public Guid TenantId { get; set; }
        public byte[] Image { get; set; }
        public string ImageSrc { get; set; }
        public string Country { get; set; }
        public string Title { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public Int32 TotalCredit { get; set; }
        public string SubscriptionName { get; set; }
        public string ValidityStartFrom { get; set; }
        public string ValidityEndOn { get; set; }
        public string SubscriptionStatus { get; set; }
        public string UserID { get; set; }
    }
}