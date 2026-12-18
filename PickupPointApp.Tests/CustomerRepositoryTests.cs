using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Models;
using Xunit;

namespace PickupPointApp.Tests
{
    public class CustomerRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        [Fact]
        public void Add_Then_GetById_Returns_Customer()
        {
            var c = _db.MakeCustomer();
            c.FullName = "Иванов Иван Иванович";
            int id = _db.Customers.Add(c);
            var loaded = _db.Customers.GetById(id);
            Assert.NotNull(loaded);
            Assert.Equal("Иванов Иван Иванович", loaded.FullName);
            Assert.Equal(c.Email, loaded.Email);
            Assert.Equal(c.Phone, loaded.Phone);
            _db.Customers.Delete(id);
        }

        [Fact]
        public void GetAll_Contains_AddedCustomer()
        {
            int id = _db.NewCustomer();
            Assert.Contains(_db.Customers.GetAll(), x => x.CustomerId == id);
        }

        [Fact]
        public void Update_Changes_Customer()
        {
            int id = _db.NewCustomer();
            var c = _db.Customers.GetById(id);
            c.FullName = "Изменённый Клиент";
            _db.Customers.Update(c);
            Assert.Equal("Изменённый Клиент", _db.Customers.GetById(id).FullName);
        }

        [Fact]
        public void Delete_Removes_Customer()
        {
            int id = _db.Customers.Add(_db.MakeCustomer());
            _db.Customers.Delete(id);
            Assert.Null(_db.Customers.GetById(id));
        }

        [Fact]
        public void GetById_Missing_ReturnsNull()
        {
            Assert.Null(_db.Customers.GetById(-1));
        }

        [Fact]
        public void Add_DuplicateEmail_ThrowsSqlException()
        {
            int id = _db.NewCustomer();
            var dup = _db.MakeCustomer();
            dup.Email = _db.Customers.GetById(id).Email;
            Assert.Throws<SqlException>(() => _db.Customers.Add(dup));
        }

        [Fact]
        public void Add_NullFullName_ThrowsSqlException()
        {
            var c = _db.MakeCustomer();
            c.FullName = null;
            Assert.Throws<SqlException>(() => _db.Customers.Add(c));
        }
    }
}
