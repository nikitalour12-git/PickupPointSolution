using System;
using System.Collections.Generic;
using System.Linq;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Services
{
    public class OrderService
    {
        public static readonly string[] Statuses = { "Новый", "В пути", "В ПВЗ", "Выдан", "Возврат" };

        public bool IsValidStatus(string status)
        {
            return status != null && Array.IndexOf(Statuses, status) >= 0;
        }

        public decimal CalculateTotal(IEnumerable<OrderDetail> items)
        {
            return items.Sum(i => i.Total);
        }
    }
}
