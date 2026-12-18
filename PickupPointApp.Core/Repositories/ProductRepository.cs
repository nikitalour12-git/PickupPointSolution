using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories
{
    public class ProductRepository : RepositoryBase<Product>
    {
        public ProductRepository(string connectionString) : base(new DbConnectionFactory(connectionString))
        {
        }

        public ProductRepository(IDbConnectionFactory factory) : base(factory)
        {
        }

        protected override string TableName { get { return "Products"; } }
        protected override string KeyColumn { get { return "ProductId"; } }
        protected override string SelectSql { get { return "SELECT ProductId, Name, Article, Price FROM Products"; } }
        protected override string InsertSql
        {
            get { return "INSERT INTO Products (Name, Article, Price) OUTPUT INSERTED.ProductId VALUES (@Name, @Article, @Price)"; }
        }
        protected override string UpdateSql
        {
            get { return "UPDATE Products SET Name = @Name, Article = @Article, Price = @Price WHERE ProductId = @Id"; }
        }

        protected override int GetId(Product entity)
        {
            return entity.ProductId;
        }

        protected override Product Map(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Article = reader.GetString(2),
                Price = reader.GetDecimal(3)
            };
        }

        protected override void SetParameters(SqlCommand cmd, Product entity)
        {
            DbHelper.AddParam(cmd, "@Name", entity.Name);
            DbHelper.AddParam(cmd, "@Article", entity.Article);
            DbHelper.AddParam(cmd, "@Price", entity.Price);
        }
    }
}
