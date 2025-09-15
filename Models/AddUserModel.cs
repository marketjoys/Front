using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class AddUserModel
    {
        [StringLength(50, ErrorMessage = "Max 50 characters are allowed.", MinimumLength = 1)]
        public string FirstName { get; set; }
        [StringLength(50, ErrorMessage = "Max 50 characters are allowed.")]
        public string LastName { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "Only Digits Allowed.")]
        [StringLength(12)]
        public string ContactNumber { get; set; }

        [Required]
        [Display(Name = "Email")]
        [RegularExpression(@"^([A-Za-z0-9][^'!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ][a-zA-z0-9-._][^!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ]*\@[a-zA-Z0-9][^!&@\\#*$%^?<>()+=':;~`.\[\]{}|/,₹€ ]*\.[a-zA-Z]{2,6})$", ErrorMessage = "Please enter a valid Email.")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{6,}$",
        ErrorMessage = "Your password must be at least 6 characters long, contain at least 1 special character and 1 number and have a mixture of uppercase and lowercase letters.")]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [StringLength(20, ErrorMessage = "The Password must be 6 - 20 characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [StringLength(25, ErrorMessage = "Max 25 characters are allowed.", MinimumLength = 1)]
        public string Title { get; set; }

        public string Country { get; set; }
        public string UserProfileid { get; set; }
        public string tenantid { get; set; }
        public string[] image { get; set; }

    }
}