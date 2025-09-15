using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SortingModel
    {
       public string ColumnName { get; set; }
        public string SortType { get; set; }
        public List<ContactsViewModel> model { get; set; }



    }
}