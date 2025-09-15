using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MyListPaginationModel
    {
        public MyListPaginationModel()
        {
            paging = new PaginationEntity();
        }
        public string listid { get; set; }
        public PaginationEntity paging { get; set; }

        public List<string> uncheckids { get; set; }
        public List<string> checkids { get; set; }
    }
}