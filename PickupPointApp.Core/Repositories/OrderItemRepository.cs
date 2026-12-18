using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class OrderItemRepository : RepositoryBase<OrderItem>
    {
        public OrderItemRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public OrderItemRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "OrderItems"; } }
        protected override string KeyColumn { get { return "OrderItemId"; } }
        protected override string SelectSql { get { return "SELECT OrderItemId, OrderId, ProductId, Quantity, UnitPrice FROM OrderItems"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) OUTPUT INSERTED.OrderItemId VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE OrderItems SET OrderId = @OrderId, ProductId = @ProductId, Quantity = @Quantity, UnitPrice = @UnitPrice WHERE OrderItemId = @Id"; }
        }

        protected override int GetId(OrderItem entity)
        {
            return entity.OrderItemId;
        }

        protected override OrderItem Map(SqlDataReader reader)
        {
            return new OrderItem
            {
                OrderItemId = reader.GetInt32(0),
                OrderId = reader.GetInt32(1),
                ProductId = reader.GetInt32(2),
                Quantity = reader.GetInt32(3),
                UnitPrice = reader.GetDecimal(4)
            };
        }

        protected override void SetParameters(SqlCommand cmd, OrderItem entity)
        {
            DbHelper.AddParam(cmd, "@OrderId", entity.OrderId);
            DbHelper.AddParam(cmd, "@ProductId", entity.ProductId);
            DbHelper.AddParam(cmd, "@Quantity", entity.Quantity);
            DbHelper.AddParam(cmd, "@UnitPrice", entity.UnitPrice);
        }
    }
}
