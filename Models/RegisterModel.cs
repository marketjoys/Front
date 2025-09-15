using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class RegisterModel
    {
        public string FirstName { get; set; }
        public string Company { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Gender { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }    
        public string ConfirmPassword { get; set; }      
        public string AboutUs { get; set; }
        public string Description { get; set; }
    //    public List<PlanDetailsEntity> PlanDetails { get; set; }
        public string SubscriptionMasterId { get; set; }
        public string CreditCardName { get; set; }
        public string CreditCardNumber { get; set; }
        public string ExpirationDate { get; set; }
        public string CvvNumber { get; set; }
    }
}