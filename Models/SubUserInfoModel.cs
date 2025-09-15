using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SubUserInfoModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }       
        public string Email { get; set; }       
        public string Title { get; set; }
        public string Country { get; set; }
        public string RoleName { get; set; }
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsOwner { get; set; }
        public bool EmailConfirmed { get; set; }
    }
}