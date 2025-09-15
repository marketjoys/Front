using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class AccountSearchParamAndProfileModel
    {
        public ContactsProfileEntity profileentity { get; set; }
        public AccountSearchParam accparam { get; set; }
    }
}