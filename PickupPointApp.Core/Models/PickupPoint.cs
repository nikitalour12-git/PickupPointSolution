using System;

namespace PickupPointApp.Core.Models
{
    public class PickupPoint
    {
        public int PickupPointId { get; set; }
        public string Code { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string WorkingHours { get; set; }
        public string Phone { get; set; }
    }
}
