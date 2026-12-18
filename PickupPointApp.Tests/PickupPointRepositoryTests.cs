using Microsoft.Data.SqlClient;
using Xunit;

namespace PickupPointApp.Tests
{
    public class PickupPointRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        [Fact]
        public void Add_Then_GetById_Returns_Point()
        {
            var p = _db.MakePoint();
            int id = _db.Points.Add(p);
            var loaded = _db.Points.GetById(id);
            Assert.Equal(p.Code, loaded.Code);
            Assert.Equal(p.City, loaded.City);
            Assert.Equal(p.Address, loaded.Address);
            Assert.Equal(p.WorkingHours, loaded.WorkingHours);
            Assert.Equal(p.Phone, loaded.Phone);
            _db.Points.Delete(id);
        }

        [Fact]
        public void GetAll_Contains_AddedPoint()
        {
            int id = _db.NewPoint();
            Assert.Contains(_db.Points.GetAll(), x => x.PickupPointId == id);
        }

        [Fact]
        public void Update_Changes_Point()
        {
            int id = _db.NewPoint();
            var p = _db.Points.GetById(id);
            p.City = "Новоград";
            _db.Points.Update(p);
            Assert.Equal("Новоград", _db.Points.GetById(id).City);
        }

        [Fact]
        public void Delete_Removes_Point()
        {
            int id = _db.Points.Add(_db.MakePoint());
            _db.Points.Delete(id);
            Assert.Null(_db.Points.GetById(id));
        }

        [Fact]
        public void Add_DuplicateCode_ThrowsSqlException()
        {
            int id = _db.NewPoint();
            var dup = _db.MakePoint();
            dup.Code = _db.Points.GetById(id).Code;
            Assert.Throws<SqlException>(() => _db.Points.Add(dup));
        }

        [Fact]
        public void Delete_PointWithEmployee_ThrowsSqlException()
        {
            int pid = _db.NewPoint();
            _db.NewEmployee(pid);
            Assert.Throws<SqlException>(() => _db.Points.Delete(pid));
        }
    }
}
