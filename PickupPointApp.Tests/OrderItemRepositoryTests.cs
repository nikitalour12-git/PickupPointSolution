using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Models;
using Xunit;

namespace PickupPointApp.Tests
{
    public class OrderItemRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        private int NewOrderId()
        {
            return _db.NewOrder(_db.MakeOrder(_db.NewCustomer(), _db.NewPoint()));
        }

        [Fact]
        public void Add_Then_GetById_Returns_Item()
        {
            int oid = NewOrderId();
            int pid = _db.NewProduct(80m);
            int id = _db.Items.Add(new OrderItem { OrderId = oid, ProductId = pid, Quantity = 2, UnitPrice = 80m });
            var item = _db.Items.GetById(id);
            Assert.Equal(oid, item.OrderId);
            Assert.Equal(pid, item.ProductId);
            Assert.Equal(2, item.Quantity);
            Assert.Equal(80m, item.UnitPrice);
        }

        [Fact]
        public void GetAll_Contains_AddedItem()
        {
            int id = _db.Items.Add(new OrderItem { OrderId = NewOrderId(), ProductId = _db.NewProduct(), Quantity = 1, UnitPrice = 100m });
            Assert.Contains(_db.Items.GetAll(), x => x.OrderItemId == id);
        }

        [Fact]
        public void Update_Changes_Quantity()
        {
            int id = _db.Items.Add(new OrderItem { OrderId = NewOrderId(), ProductId = _db.NewProduct(), Quantity = 1, UnitPrice = 100m });
            var item = _db.Items.GetById(id);
            item.Quantity = 5;
            _db.Items.Update(item);
            Assert.Equal(5, _db.Items.GetById(id).Quantity);
        }

        [Fact]
        public void Delete_Removes_Item()
        {
            int id = _db.Items.Add(new OrderItem { OrderId = NewOrderId(), ProductId = _db.NewProduct(), Quantity = 1, UnitPrice = 100m });
            _db.Items.Delete(id);
            Assert.Null(_db.Items.GetById(id));
        }

        [Theory]
        [InlineData(0, 100)]
        [InlineData(-1, 100)]
        [InlineData(1, 0)]
        [InlineData(1, -5)]
        public void Add_InvalidQuantityOrPrice_ThrowsSqlException(int qty, int price)
        {
            var item = new OrderItem { OrderId = NewOrderId(), ProductId = _db.NewProduct(), Quantity = qty, UnitPrice = price };
            Assert.Throws<SqlException>(() => _db.Items.Add(item));
        }

        [Fact]
        public void Add_DuplicateProductInOrder_ThrowsSqlException()
        {
            int oid = NewOrderId();
            int pid = _db.NewProduct();
            _db.Items.Add(new OrderItem { OrderId = oid, ProductId = pid, Quantity = 1, UnitPrice = 100m });
            Assert.Throws<SqlException>(() =>
                _db.Items.Add(new OrderItem { OrderId = oid, ProductId = pid, Quantity = 1, UnitPrice = 100m }));
        }

        [Fact]
        public void Delete_Product_UsedInOrder_ThrowsSqlException()
        {
            int pid = _db.NewProduct();
            _db.Items.Add(new OrderItem { OrderId = NewOrderId(), ProductId = pid, Quantity = 1, UnitPrice = 100m });
            Assert.Throws<SqlException>(() => _db.Products.Delete(pid));
        }
    }
}
