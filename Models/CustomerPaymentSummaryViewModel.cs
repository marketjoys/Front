using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class CustomerPaymentSummaryViewModel
    {
        public CustomerPaymentSummaryViewModel()
        {
            Payments = new List<CustomerPaymentSummaryEntity>();
        }

        public List<CustomerPaymentSummaryEntity> Payments { get; set; }
        public float TotalAmount { get; set; }
        public float LastMonthAmount { get; set; }

    }
}