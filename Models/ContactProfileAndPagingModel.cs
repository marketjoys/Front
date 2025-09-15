using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ContactProfileAndPagingModel
    {
        public ContactsProfileEntity entity { get; set; }
        public PaginationEntity paging { get; set; }
    }
}