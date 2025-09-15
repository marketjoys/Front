using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MySearchesViewModel
    {
        public MySearchesViewModel()
        {
            MySearches = new List<MySearchModel>();
        }

        public List<MySearchModel> MySearches { get; set; }

      
    }
}