using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class CustomerRepository : RepositoryBase<Customer>
    {
        public CustomerRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public CustomerRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "Customers"; } }
        protected override string KeyColumn { get { return "CustomerId"; } }
        protected override string SelectSql { get { return "SELECT CustomerId, FullName, Phone, Email FROM Customers"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO Customers (FullName, Phone, Email) OUTPUT INSERTED.CustomerId VALUES (@FullName, @Phone, @Email)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE Customers SET FullName = @FullName, Phone = @Phone, Email = @Email WHERE CustomerId = @Id"; }
        }

        protected override int GetId(Customer entity)
        {
            return entity.CustomerId;
        }

        protected override Customer Map(SqlDataReader reader)
        {
            return new Customer
            {
                CustomerId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2),
                Email = reader.GetString(3)
            };
        }

        protected override void SetParameters(SqlCommand cmd, Customer entity)
        {
            DbHelper.AddParam(cmd, "@FullName", entity.FullName);
            DbHelper.AddParam(cmd, "@Phone", entity.Phone);
            DbHelper.AddParam(cmd, "@Email", entity.Email);
        }
    }
}
