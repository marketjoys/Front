using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class PaginationModel
    {
        public PaginationModel()
        {
            pagingentity = new PaginationEntity();
        }
        public string ButtonType { get; set; }
          public  int RowsPerPage { get; set; }
        public string IsChecked { get; set; }
        public string SortColumn { get; set; }
        public string SortType { get; set; }
        public ContactSearchParamEntity contactsearchparam { get; set; }

        public AccountSearchParam accountsearchparam { get; set; }
        public int PageNumber { get; set; }
        public int UpdatePageNumber { get; set; }
        public PaginationEntity pagingentity { get; set; }
        public List<Guid> Adminuncheck { get; set; }
        public List<Guid> AdminCheckedIds { get; set; }
    }
}