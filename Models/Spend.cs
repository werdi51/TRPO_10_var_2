using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trpo_10_Vaar_2.Models
{
    public class Spend
    {
        public string CategoryName { get; set; }
        public double Count { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
