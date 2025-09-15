using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class NotificationViewModel
    {
        public List<ActivityModel> headers { get; set; }

        public NotificationViewModel()
        {
            headers = new List<ActivityModel>();
        }
    }
}