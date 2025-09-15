using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InfoJoy.WebUI.Models;
using InfoJoy.Data;

namespace InfoJoy.WebUI.Models
{
    public class UpdatePlanViewModel
    {
        public List<PlanDetailsEntity> PlanDetails { get; set; }
        public int SubscriptionMasterID { get; set; }
        public string SubscriptionName { get; set; }
        public string ZohoSubscriptionId { get; set; }
        public int Price { get; set; }
        public int DiscountOnYearlyCycle { get; set; }
        public int CreditPerCycle { get; set; }
        public int UserLimit { get; set; }
        public string ZohoPlanId { get; set; }
        public string TenantId { get; set; }
        public string ZohoCustomerId { get; set; }
        public int UsedCredits { get; set; }
        public DateTime ValidityStartFrom { get; set; }
        public DateTime ValidityEndOn { get; set; }
        public bool IsDowngradeRequested { get; set; }
    }
}