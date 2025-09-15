using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class PaginationModelAccount
    {

        public PaginationModelAccount()
        {
            Accountsearchparam = new AccountSearchParam();
            pagingentity = new PaginationEntity();
        }
        public string ButtonType { get; set; }
        public int RowsPerPage { get; set; }
        public string IsChecked { get; set; }
        public string SortColumn { get; set; }
        public string SortType { get; set; }
        public AccountSearchParam Accountsearchparam { get; set; }
        public PaginationEntity pagingentity { get; set; }
        public List<Guid> AdminAccountUncheck { get; set; }
        public List<Guid> AdminAccountCheckedIds { get; set; }
    }
}