using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class AdminContactSearchParamAndPagingModel
    {
        public AdminContactSearchParamAndPagingModel()
        {
            paging = new PaginationEntity();
            param = new SearchModel();
        }
        public PaginationEntity paging { get; set; }

        public SearchModel param { get; set; }
    }
}