using System;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Repositories;
using Xunit;

namespace PickupPointApp.Tests
{
    public class DbConnectionFactoryTests
    {
        [Fact]
        public void CreateConnection_ReturnsOpenConnection()
        {
            using (var conn = new DbConnectionFactory(TestDb.Cs).CreateConnection())
                Assert.Equal(System.Data.ConnectionState.Open, conn.State);
        }

        [Fact]
        public void CreateConnection_UnreachableServer_ThrowsSqlException()
        {
            var factory = new DbConnectionFactory("Server=localhost,1;Database=X;Trusted_Connection=True;Connect Timeout=1;");
            Assert.Throws<SqlException>(() => factory.CreateConnection());
        }

        [Fact]
        public void CreateConnection_MalformedString_ThrowsArgumentException()
        {
            var factory = new DbConnectionFactory("это не строка подключения");
            Assert.ThrowsAny<ArgumentException>(() => factory.CreateConnection());
        }

        [Fact]
        public void Repositories_AcceptConnectionFactory()
        {
            var f = new DbConnectionFactory(TestDb.Cs);
            Assert.NotNull(new PickupPointRepository(f).GetAll());
            Assert.NotNull(new EmployeeRepository(f).GetAll());
            Assert.NotNull(new CustomerRepository(f).GetAll());
            Assert.NotNull(new ProductRepository(f).GetAll());
            Assert.NotNull(new OrderRepository(f).GetAll());
            Assert.NotNull(new OrderItemRepository(f).GetAll());
        }
    }
}
