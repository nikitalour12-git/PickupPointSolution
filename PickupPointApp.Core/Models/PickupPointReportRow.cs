using System;

namespace PickupPointApp.Core.Models
{
    public class PickupPointReportRow
    {
        public int PickupPointId { get; set; }
        public string Code { get; set; }
        public string Address { get; set; }
        public int IssuedCount { get; set; }
    }
}
