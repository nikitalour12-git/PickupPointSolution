using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class PickupPointRepository : RepositoryBase<PickupPoint>
    {
        public PickupPointRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public PickupPointRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "PickupPoints"; } }
        protected override string KeyColumn { get { return "PickupPointId"; } }
        protected override string SelectSql { get { return "SELECT PickupPointId, Code, City, Address, WorkingHours, Phone FROM PickupPoints"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO PickupPoints (Code, City, Address, WorkingHours, Phone) OUTPUT INSERTED.PickupPointId VALUES (@Code, @City, @Address, @WorkingHours, @Phone)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE PickupPoints SET Code = @Code, City = @City, Address = @Address, WorkingHours = @WorkingHours, Phone = @Phone WHERE PickupPointId = @Id"; }
        }

        protected override int GetId(PickupPoint entity)
        {
            return entity.PickupPointId;
        }

        protected override PickupPoint Map(SqlDataReader reader)
        {
            return new PickupPoint
            {
                PickupPointId = reader.GetInt32(0),
                Code = reader.GetString(1),
                City = reader.GetString(2),
                Address = reader.GetString(3),
                WorkingHours = reader.GetString(4),
                Phone = reader.GetString(5)
            };
        }

        protected override void SetParameters(SqlCommand cmd, PickupPoint entity)
        {
            DbHelper.AddParam(cmd, "@Code", entity.Code);
            DbHelper.AddParam(cmd, "@City", entity.City);
            DbHelper.AddParam(cmd, "@Address", entity.Address);
            DbHelper.AddParam(cmd, "@WorkingHours", entity.WorkingHours);
            DbHelper.AddParam(cmd, "@Phone", entity.Phone);
        }
    }
}
