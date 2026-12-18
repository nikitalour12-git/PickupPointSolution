using System;

namespace PickupPointApp.Core.Models
{
    public class OrderDetail
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public string Article { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Total
        {
            get { return Quantity * UnitPrice; }
        }
    }
}
