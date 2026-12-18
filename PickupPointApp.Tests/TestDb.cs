using System;
using System.Collections.Generic;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Repositories;

namespace PickupPointApp.Tests
{
    /// <summary>
    /// Помощник тестов: создаёт данные в тестовой БД PickupPointDB_Test и удаляет их в Dispose.
    /// </summary>
    public sealed class TestDb : IDisposable
    {
        public const string Cs =
            "Server=localhost\\SQLEXPRESS;Database=PickupPointDB_Test;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

        private readonly List<Action> _cleanup = new List<Action>();

        public PickupPointRepository Points = new PickupPointRepository(Cs);
        public EmployeeRepository Employees = new EmployeeRepository(Cs);
        public CustomerRepository Customers = new CustomerRepository(Cs);
        public ProductRepository Products = new ProductRepository(Cs);
        public OrderRepository Orders = new OrderRepository(Cs);
        public OrderItemRepository Items = new OrderItemRepository(Cs);

        public static string Uid()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 10);
        }

        public PickupPoint MakePoint()
        {
            return new PickupPoint { Code = "T-" + Uid(), City = "Тестоград", Address = "ул. Тестовая, 1", WorkingHours = "09:00–18:00", Phone = "+79990000000" };
        }

        public Customer MakeCustomer()
        {
            return new Customer { FullName = "Тестов Тест Тестович", Phone = "+79990001122", Email = Uid() + "@test.local" };
        }

        public Product MakeProduct(decimal price = 100m)
        {
            return new Product { Name = "Тестовый товар", Article = "T-" + Uid(), Price = price };
        }

        public int NewPoint()
        {
            int id = Points.Add(MakePoint());
            _cleanup.Add(() => Points.Delete(id));
            return id;
        }

        public int NewEmployee(int pointId)
        {
            int id = Employees.Add(new Employee { FullName = "Сотрудников Сотрудник", Position = "Оператор", Phone = "+79990002233", PickupPointId = pointId });
            _cleanup.Add(() => Employees.Delete(id));
            return id;
        }

        public int NewCustomer()
        {
            int id = Customers.Add(MakeCustomer());
            _cleanup.Add(() => Customers.Delete(id));
            return id;
        }

        public int NewProduct(decimal price = 100m)
        {
            int id = Products.Add(MakeProduct(price));
            _cleanup.Add(() => Products.Delete(id));
            return id;
        }

        public Order MakeOrder(int customerId, int pointId, string status = "Новый")
        {
            return new Order
            {
                OrderNumber = "T-" + Uid(),
                CustomerId = customerId,
                PickupPointId = pointId,
                CreatedAt = new DateTime(2001, 5, 1, 10, 0, 0),
                Status = status
            };
        }

        public int NewOrder(Order order)
        {
            int id = Orders.Add(order);
            _cleanup.Add(() => Orders.Delete(id));
            return id;
        }

        public void Dispose()
        {
            for (int i = _cleanup.Count - 1; i >= 0; i--) _cleanup[i]();
        }
    }
}
