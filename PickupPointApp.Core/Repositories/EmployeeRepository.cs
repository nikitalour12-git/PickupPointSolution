using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class EmployeeRepository : RepositoryBase<Employee>
    {
        public EmployeeRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public EmployeeRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "Employees"; } }
        protected override string KeyColumn { get { return "EmployeeId"; } }
        protected override string SelectSql { get { return "SELECT EmployeeId, FullName, Position, Phone, PickupPointId FROM Employees"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO Employees (FullName, Position, Phone, PickupPointId) OUTPUT INSERTED.EmployeeId VALUES (@FullName, @Position, @Phone, @PickupPointId)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE Employees SET FullName = @FullName, Position = @Position, Phone = @Phone, PickupPointId = @PickupPointId WHERE EmployeeId = @Id"; }
        }

        protected override int GetId(Employee entity)
        {
            return entity.EmployeeId;
        }

        protected override Employee Map(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Position = reader.GetString(2),
                Phone = reader.GetString(3),
                PickupPointId = reader.GetInt32(4)
            };
        }

        protected override void SetParameters(SqlCommand cmd, Employee entity)
        {
            DbHelper.AddParam(cmd, "@FullName", entity.FullName);
            DbHelper.AddParam(cmd, "@Position", entity.Position);
            DbHelper.AddParam(cmd, "@Phone", entity.Phone);
            DbHelper.AddParam(cmd, "@PickupPointId", entity.PickupPointId);
        }
    }
}
