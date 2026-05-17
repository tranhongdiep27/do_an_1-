using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Do_an_1.DTO
{
    internal class PredictionDTO
    {
        public int PredictionID { get; set; }
        public int CustomerID { get; set; }
        public float PredictedAmount { get; set; }
        public DateTime PredictDate { get; set; }
    }
}
