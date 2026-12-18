using System;

namespace PickupPointApp.Core.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public int PickupPointId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public DateTime? ArrivedAt { get; set; }
        public DateTime? IssuedAt { get; set; }
        public int? IssuedByEmployeeId { get; set; }
    }
}
