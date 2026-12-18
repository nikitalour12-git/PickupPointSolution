using System;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Models;
using Xunit;

namespace PickupPointApp.Tests
{
    public class OrderRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        private int Customer() { return _db.NewCustomer(); }
        private int Point() { return _db.NewPoint(); }

        [Fact]
        public void Add_Then_GetById_Returns_Order_WithNullDates()
        {
            var o = _db.MakeOrder(Customer(), Point());
            int id = _db.NewOrder(o);
            var loaded = _db.Orders.GetById(id);
            Assert.Equal(o.OrderNumber, loaded.OrderNumber);
            Assert.Equal("Новый", loaded.Status);
            Assert.Equal(o.CreatedAt, loaded.CreatedAt);
            Assert.Null(loaded.ArrivedAt);
            Assert.Null(loaded.IssuedAt);
            Assert.Null(loaded.IssuedByEmployeeId);
        }

        [Fact]
        public void Add_IssuedOrder_StoresDatesAndEmployee()
        {
            int pid = Point();
            int emp = _db.NewEmployee(pid);
            var o = _db.MakeOrder(Customer(), pid, "Выдан");
            o.ArrivedAt = new DateTime(2001, 5, 3);
            o.IssuedAt = new DateTime(2001, 5, 5);
            o.IssuedByEmployeeId = emp;
            var loaded = _db.Orders.GetById(_db.NewOrder(o));
            Assert.Equal(new DateTime(2001, 5, 3), loaded.ArrivedAt);
            Assert.Equal(new DateTime(2001, 5, 5), loaded.IssuedAt);
            Assert.Equal(emp, loaded.IssuedByEmployeeId);
        }

        [Fact]
        public void GetAll_Contains_AddedOrder()
        {
            int id = _db.NewOrder(_db.MakeOrder(Customer(), Point()));
            Assert.Contains(_db.Orders.GetAll(), x => x.OrderId == id);
        }

        [Fact]
        public void Update_Changes_Status()
        {
            int id = _db.NewOrder(_db.MakeOrder(Customer(), Point()));
            var o = _db.Orders.GetById(id);
            o.Status = "В пути";
            _db.Orders.Update(o);
            Assert.Equal("В пути", _db.Orders.GetById(id).Status);
        }

        [Fact]
        public void Delete_Removes_Order()
        {
            int id = _db.Orders.Add(_db.MakeOrder(Customer(), Point()));
            _db.Orders.Delete(id);
            Assert.Null(_db.Orders.GetById(id));
        }

        [Fact]
        public void GetByStatus_Returns_OnlyOrdersWithStatus()
        {
            int id = _db.NewOrder(_db.MakeOrder(Customer(), Point(), "В ПВЗ"));
            var list = _db.Orders.GetByStatus("В ПВЗ");
            Assert.Contains(list, x => x.OrderId == id);
            Assert.All(list, x => Assert.Equal("В ПВЗ", x.Status));
        }

        [Fact]
        public void Search_ByOrderNumber_FindsOrder()
        {
            var o = _db.MakeOrder(Customer(), Point());
            int id = _db.NewOrder(o);
            Assert.Contains(_db.Orders.Search(o.OrderNumber), x => x.OrderId == id);
        }

        [Fact]
        public void Search_ByCustomerName_FindsOrder()
        {
            var c = _db.MakeCustomer();
            c.FullName = "Уникальнов-" + TestDb.Uid();
            int cid = _db.Customers.Add(c);
            int id = _db.NewOrder(_db.MakeOrder(cid, Point()));
            Assert.Contains(_db.Orders.Search(c.FullName), x => x.OrderId == id);
            _db.Orders.Delete(id);
            _db.Customers.Delete(cid);
        }

        [Fact]
        public void Search_NullQuery_ReturnsAll()
        {
            int id = _db.NewOrder(_db.MakeOrder(Customer(), Point()));
            Assert.Contains(_db.Orders.Search(null), x => x.OrderId == id);
        }

        [Fact]
        public void Search_NoMatch_ReturnsEmpty()
        {
            Assert.Empty(_db.Orders.Search("нет-такого-" + TestDb.Uid()));
        }

        [Fact]
        public void GetOrderDetails_Returns_ItemsWithProductName()
        {
            int oid = _db.NewOrder(_db.MakeOrder(Customer(), Point()));
            var prod = _db.MakeProduct(150m);
            prod.Name = "Деталь-" + TestDb.Uid();
            int pid = _db.Products.Add(prod);
            try
            {
                _db.Items.Add(new OrderItem { OrderId = oid, ProductId = pid, Quantity = 3, UnitPrice = 150m });
                var details = _db.Orders.GetOrderDetails(oid);
                Assert.Single(details);
                Assert.Equal(prod.Name, details[0].ProductName);
                Assert.Equal(prod.Article, details[0].Article);
                Assert.Equal(3, details[0].Quantity);
                Assert.Equal(450m, details[0].Total);
            }
            finally
            {
                _db.Orders.Delete(oid);
                _db.Products.Delete(pid);
            }
        }

        [Fact]
        public void GetIssuedReport_Counts_IssuedOrdersPerPoint()
        {
            int pid = Point();
            int emp = _db.NewEmployee(pid);
            var o = _db.MakeOrder(Customer(), pid, "Выдан");
            o.IssuedAt = new DateTime(2001, 5, 10);
            o.IssuedByEmployeeId = emp;
            _db.NewOrder(o);
            var report = _db.Orders.GetIssuedReport(new DateTime(2001, 5, 1), new DateTime(2001, 6, 1));
            var row = report.Single(r => r.PickupPointId == pid);
            Assert.Equal(1, row.IssuedCount);
            Assert.False(string.IsNullOrEmpty(row.Code));
            Assert.False(string.IsNullOrEmpty(row.Address));
            var outside = _db.Orders.GetIssuedReport(new DateTime(2002, 1, 1), new DateTime(2002, 2, 1));
            Assert.Equal(0, outside.Single(r => r.PickupPointId == pid).IssuedCount);
        }

        [Fact]
        public void Add_InvalidStatus_ThrowsSqlException()
        {
            var o = _db.MakeOrder(Customer(), Point(), "Неизвестно");
            Assert.Throws<SqlException>(() => _db.Orders.Add(o));
        }

        [Fact]
        public void Add_IssuedWithoutIssueData_ThrowsSqlException()
        {
            var o = _db.MakeOrder(Customer(), Point(), "Выдан");
            Assert.Throws<SqlException>(() => _db.Orders.Add(o));
        }

        [Fact]
        public void Add_ArrivedBeforeCreated_ThrowsSqlException()
        {
            var o = _db.MakeOrder(Customer(), Point());
            o.ArrivedAt = o.CreatedAt.AddDays(-1);
            Assert.Throws<SqlException>(() => _db.Orders.Add(o));
        }

        [Fact]
        public void Add_UnknownCustomer_ThrowsSqlException()
        {
            var o = _db.MakeOrder(-1, Point());
            Assert.Throws<SqlException>(() => _db.Orders.Add(o));
        }
    }
}
