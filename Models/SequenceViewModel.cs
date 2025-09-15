using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InfoJoy.WebUI.Models
{
    public class SequenceViewModel
    {
        public SequenceViewModel()
        {
            Sequencing = new List<SequencingModel>();
        }

        public List<SequencingModel> Sequencing { get; set; }
        public string SequenceOn { get; set; }

    }
}