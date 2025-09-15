using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class LocationSearchModel
    { 
        public string[] Country { get; set; }
        public string[] State { get; set; }
        public string[] City { get; set; }
    }
}