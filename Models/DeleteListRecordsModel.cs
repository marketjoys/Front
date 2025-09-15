using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class DeleteListRecordsModel
    {
        public DeleteListRecordsModel()
        {
            userlist = new UserListEntity();
        }
        public string RecordsID { get; set; }
        public UserListEntity userlist { get; set; }
        public List<string> listcheckids { get; set; }

    }
}