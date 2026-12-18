using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class OrderRepository : RepositoryBase<Order>
    {
        public OrderRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public OrderRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "Orders"; } }
        protected override string KeyColumn { get { return "OrderId"; } }
        protected override string SelectSql { get { return "SELECT OrderId, OrderNumber, CustomerId, PickupPointId, CreatedAt, Status, ArrivedAt, IssuedAt, IssuedByEmployeeId FROM Orders"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO Orders (OrderNumber, CustomerId, PickupPointId, CreatedAt, Status, ArrivedAt, IssuedAt, IssuedByEmployeeId) OUTPUT INSERTED.OrderId VALUES (@OrderNumber, @CustomerId, @PickupPointId, @CreatedAt, @Status, @ArrivedAt, @IssuedAt, @IssuedByEmployeeId)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE Orders SET OrderNumber = @OrderNumber, CustomerId = @CustomerId, PickupPointId = @PickupPointId, CreatedAt = @CreatedAt, Status = @Status, ArrivedAt = @ArrivedAt, IssuedAt = @IssuedAt, IssuedByEmployeeId = @IssuedByEmployeeId WHERE OrderId = @Id"; }
        }

        protected override int GetId(Order entity)
        {
            return entity.OrderId;
        }

        protected override Order Map(SqlDataReader reader)
        {
            return new Order
            {
                OrderId = reader.GetInt32(0),
                OrderNumber = reader.GetString(1),
                CustomerId = reader.GetInt32(2),
                PickupPointId = reader.GetInt32(3),
                CreatedAt = reader.GetDateTime(4),
                Status = reader.GetString(5),
                ArrivedAt = DbHelper.GetNullableDateTime(reader, 6),
                IssuedAt = DbHelper.GetNullableDateTime(reader, 7),
                IssuedByEmployeeId = DbHelper.GetNullableInt(reader, 8)
            };
        }

        protected override void SetParameters(SqlCommand cmd, Order entity)
        {
            DbHelper.AddParam(cmd, "@OrderNumber", entity.OrderNumber);
            DbHelper.AddParam(cmd, "@CustomerId", entity.CustomerId);
            DbHelper.AddParam(cmd, "@PickupPointId", entity.PickupPointId);
            DbHelper.AddParam(cmd, "@CreatedAt", entity.CreatedAt);
            DbHelper.AddParam(cmd, "@Status", entity.Status);
            DbHelper.AddParam(cmd, "@ArrivedAt", entity.ArrivedAt);
            DbHelper.AddParam(cmd, "@IssuedAt", entity.IssuedAt);
            DbHelper.AddParam(cmd, "@IssuedByEmployeeId", entity.IssuedByEmployeeId);
        }

        private static readonly string[] ColumnNames =
            { "OrderId", "OrderNumber", "CustomerId", "PickupPointId", "CreatedAt", "Status", "ArrivedAt", "IssuedAt", "IssuedByEmployeeId" };

        private static string Columns(string prefix)
        {
            return string.Join(", ", ColumnNames.Select(c => prefix + c));
        }

        /// <summary>Фильтр заказов по статусу.</summary>
        public List<Order> GetByStatus(string status)
        {
            return Query("SELECT " + Columns("o.") + " FROM Orders o WHERE o.Status = @Status ORDER BY o.OrderId",
                cmd => DbHelper.AddParam(cmd, "@Status", status));
        }

        /// <summary>Поиск по номеру заказа или ФИО клиента.</summary>
        public List<Order> Search(string query)
        {
            string pattern = "%" + (query ?? string.Empty) + "%";
            return Query("SELECT " + Columns("o.") + " FROM Orders o JOIN Customers c ON c.CustomerId = o.CustomerId " +
                         "WHERE o.OrderNumber LIKE @Q OR c.FullName LIKE @Q ORDER BY o.OrderId",
                cmd => DbHelper.AddParam(cmd, "@Q", pattern));
        }

        /// <summary>Позиции заказа с наименованием товара.</summary>
        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            return QueryAs(
                "SELECT oi.OrderItemId, oi.OrderId, p.Name, p.Article, oi.Quantity, oi.UnitPrice " +
                "FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE oi.OrderId = @OrderId ORDER BY oi.OrderItemId",
                cmd => DbHelper.AddParam(cmd, "@OrderId", orderId),
                reader => new OrderDetail
                {
                    OrderItemId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    Article = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5)
                });
        }

        /// <summary>Отчёт: количество выданных заказов по каждому ПВЗ за период [from; to).</summary>
        public List<PickupPointReportRow> GetIssuedReport(DateTime from, DateTime to)
        {
            return QueryAs(
                "SELECT p.PickupPointId, p.Code, p.Address, COUNT(o.OrderId) AS IssuedCount " +
                "FROM PickupPoints p LEFT JOIN Orders o ON o.PickupPointId = p.PickupPointId " +
                "AND o.Status = N'Выдан' AND o.IssuedAt >= @From AND o.IssuedAt < @To " +
                "GROUP BY p.PickupPointId, p.Code, p.Address ORDER BY p.Code",
                cmd =>
                {
                    DbHelper.AddParam(cmd, "@From", from);
                    DbHelper.AddParam(cmd, "@To", to);
                },
                reader => new PickupPointReportRow
                {
                    PickupPointId = reader.GetInt32(0),
                    Code = reader.GetString(1),
                    Address = reader.GetString(2),
                    IssuedCount = reader.GetInt32(3)
                });
        }
    }
}
