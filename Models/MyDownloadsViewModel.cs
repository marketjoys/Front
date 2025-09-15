using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MyDownloadsViewModel
    {
        public MyDownloadsViewModel()
        {
            MyDownloads = new List<MydownloadsModel>();
        }

        public List<MydownloadsModel> MyDownloads { get; set; }
    }
}