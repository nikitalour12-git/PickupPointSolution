using System;

namespace PickupPointApp.Core.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public int PickupPointId { get; set; }
    }
}
