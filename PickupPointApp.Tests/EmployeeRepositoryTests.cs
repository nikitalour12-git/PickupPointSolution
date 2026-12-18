using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Models;
using Xunit;

namespace PickupPointApp.Tests
{
    public class EmployeeRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        [Fact]
        public void Add_Then_GetById_Returns_Employee()
        {
            int pid = _db.NewPoint();
            int id = _db.Employees.Add(new Employee { FullName = "Работникова Анна", Position = "Менеджер", Phone = "+79991112233", PickupPointId = pid });
            var e = _db.Employees.GetById(id);
            Assert.Equal("Работникова Анна", e.FullName);
            Assert.Equal("Менеджер", e.Position);
            Assert.Equal("+79991112233", e.Phone);
            Assert.Equal(pid, e.PickupPointId);
            _db.Employees.Delete(id);
        }

        [Fact]
        public void GetAll_Contains_AddedEmployee()
        {
            int id = _db.NewEmployee(_db.NewPoint());
            Assert.Contains(_db.Employees.GetAll(), x => x.EmployeeId == id);
        }

        [Fact]
        public void Update_Changes_Employee()
        {
            int id = _db.NewEmployee(_db.NewPoint());
            var e = _db.Employees.GetById(id);
            e.Position = "Старший оператор";
            _db.Employees.Update(e);
            Assert.Equal("Старший оператор", _db.Employees.GetById(id).Position);
        }

        [Fact]
        public void Delete_Removes_Employee()
        {
            int id = _db.NewEmployee(_db.NewPoint());
            _db.Employees.Delete(id);
            Assert.Null(_db.Employees.GetById(id));
        }

        [Fact]
        public void Add_UnknownPickupPoint_ThrowsSqlException()
        {
            var e = new Employee { FullName = "Х", Position = "Х", Phone = "+79990000000", PickupPointId = -1 };
            Assert.Throws<SqlException>(() => _db.Employees.Add(e));
        }
    }
}
