using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class ClientListModel
    {
        public ClientListModel()
        {
            ClientInfos = new List<ClientInfoModel>();
        }
        public List<ClientInfoModel> ClientInfos { get; set; }
    }
}