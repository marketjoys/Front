using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InfoJoy.WebUI.Models
{
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }

    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email")]
        [EmailAddress]
       // [RegularExpression(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*", ErrorMessage = "Please enter a valid Email")]
        [RegularExpression(@"^([A-Za-z0-9][^'!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ][a-zA-z0-9-._][^!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ]*\@[a-zA-Z0-9][^!&@\\#*$%^?<>()+=':;~`.\[\]{}|/,₹€ ]*\.[a-zA-Z]{2,6})$", ErrorMessage = "Please enter a valid Email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

        
    }

    public class RegisterViewModel
    {
        public string [] image { get; set; }
        public int port { get; set; }
        public bool IsAnnual { get; set; }

        [Required]
        [Display(Name = "First name")]
        [StringLength(20, ErrorMessage = "Maximum 50 characters are allow in the First name field")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Please enter a valid First Name")]
        public string FirstName { get; set; }

        public string Host { get; set; }

        public string url { get; set; }

        //[Required]
        [Display(Name = "Company")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Company field")]
        public string Company { get; set; }

        [Display(Name = "Country")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Company field")]
        public string Country { get; set; }

        [Display(Name = "State")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the State field")]
        public string State { get; set; }

        [Display(Name = "City")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the State field")]
        public string City { get; set; }

        //[Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Last name")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Last name field")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Please enter a valid Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Title")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Title field")]
        [RegularExpression(@"^[a-zA-Z0-9\ \']+$", ErrorMessage = "Please enter a valid Title")]
        public string Title { get; set; }

        //[Required]
        [Display(Name = "Phone Number")]
        [StringLength(12, ErrorMessage = "Maximum 12 characters are allow in the Contact Number field")]
        [RegularExpression(@"^[0-9 +]*$", ErrorMessage = "Please enter a valid Number")]    
        public string PhoneNumber { get; set; }


        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        //[RegularExpression(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*", ErrorMessage = "Please enter a valid Email")]
        [RegularExpression(@"^([A-Za-z0-9][^'!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ][a-zA-z0-9-._][^!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ]*\@[a-zA-Z0-9][^!&@\\#*$%^?<>()+=':;~`.\[\]{}|/,₹€ ]*\.[a-zA-Z]{2,6})$", ErrorMessage = "Please enter a valid Email")]
        public string Email { get; set;}


        [Required]
        [RegularExpression(@"(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{6,}$",        
        ErrorMessage = "Your password must be at least 6 characters long, contain at least 1 special character and 1 number and have a mixture of uppercase and lowercase letters")]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [StringLength(20, ErrorMessage = "The Password must be 6 - 20 characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "AboutUs")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Company field")]
        public string AboutUs { get; set; }

        [Display(Name = "Description")]
        [StringLength(50, ErrorMessage = "Maximum 50 characters are allow in the Company field")]
        public string Description { get; set; }
         public List<PlanDetailsEntity> PlanDetails { get; set; }
        public int SubscriptionMasterId { get; set; }
        
    }

    public class ResetPasswordViewModel
    {
        //[Required]
        //[EmailAddress]
        //[Display(Name = "Email")]
        //public string Email { get; set; }

        [Required]
        //[RegularExpression(@"(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{6,}$",
        //ErrorMessage = "Your password must be at least 6 characters long")]
        [RegularExpression(@"(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{6,}$",
        ErrorMessage = "Your password must be at least 6 characters long, contain at least 1 special character and 1 number and have a mixture of uppercase and lowercase letters")]
        [StringLength(20, ErrorMessage = "The Password must be 6 - 20 characters long..", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        //[RegularExpression(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*", ErrorMessage = "Please enter a valid Email")]
        [RegularExpression(@"^([A-Za-z0-9][^'!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ][a-zA-z0-9-._][^!&\\#*$%^?<>()+=:;`~\[\]{}|/,₹€@ ]*\@[a-zA-Z0-9][^!&@\\#*$%^?<>()+=':;~`.\[\]{}|/,₹€ ]*\.[a-zA-Z]{2,6})$", ErrorMessage = "Please enter a valid Email")]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        [Required]
        [RegularExpression(@"(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{6,}$",
        ErrorMessage = "Your password must be at least 6 characters long, contain at least 1 special character and 1 number and have a mixture of uppercase and lowercase letters")]
        [StringLength(20, ErrorMessage = "The Password must be 6 - 20 characters long..", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
