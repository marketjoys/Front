using InfoJoy.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SequencingModel
    {
        public int SequenceID { get; set; }
        public int SeniorityID { get; set; }
        public int EmployeeNumberID { get; set; }
        public int JobFunctionID { get; set; }
        public int RevenueID { get; set; }
        public string SeniorityLevel { get; set; }
        public string NumberOfEmployees { get; set; }
        public string JobFunction { get; set; }
        public string RevenueRange { get; set; }
    }
}