using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SaveSearchModel
    {
        public UserSearchModel searchparam { get; set; }

        public string SearchName { get; set; }
        public string userid { get; set; }
    }
}