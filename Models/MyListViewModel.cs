using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class MyListViewModel
    {     
        public MyListViewModel()
        {
            headers = new List<UserContactViewModel>();
            ListDetail = new UserListEntity();
        }
        public List<UserContactViewModel> headers { get; set; }      
        public List<UserListEntity> UserList { get; set; }
        public List<SuppressionListEntity> SuppListWithCount { get; set; }
        public UserListEntity ListDetail { get; set; }
        public string PaginationStr { get; set; }
        public int ListCount { get; set; }
        public bool IsChecked { get; set; }
        public List<string> UncheckedIds { get; set; }


    }
}