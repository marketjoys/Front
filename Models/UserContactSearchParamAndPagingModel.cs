using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class UserContactSearchParamAndPagingModel
    {
        public PaginationEntity paging { get; set; }
        public UserSearchModel usersearch { get; set; }
        public UserDetails userdata { get; set; }
    }
}