using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ContactSearchParamAndContactProfileModel
    {
        public ContactSearchParamAndContactProfileModel()
        {
            profileentity = new ContactsProfileEntity();
            paramentity = new ContactSearchParamEntity();
        }
        public ContactsProfileEntity profileentity { get; set; }
        public ContactSearchParamEntity paramentity{ get; set; }
}
}