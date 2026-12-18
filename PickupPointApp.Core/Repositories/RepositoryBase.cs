using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using PickupPointApp.Core.Data;

namespace PickupPointApp.Core.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T> where T : class
    {
        protected readonly IDbConnectionFactory Factory;

        protected RepositoryBase(IDbConnectionFactory factory)
        {
            Factory = factory;
        }

        protected abstract string TableName { get; }
        protected abstract string KeyColumn { get; }
        protected abstract string SelectSql { get; }
        protected abstract string InsertSql { get; }
        protected abstract string UpdateSql { get; }
        protected abstract T Map(SqlDataReader reader);
        protected abstract void SetParameters(SqlCommand cmd, T entity);
        protected abstract int GetId(T entity);

        public List<T> GetAll()
        {
            return Query(SelectSql, null);
        }

        public T GetById(int id)
        {
            return Query(SelectSql + " WHERE " + KeyColumn + " = @Id",
                cmd => DbHelper.AddParam(cmd, "@Id", id)).FirstOrDefault();
        }

        public int Add(T entity)
        {
            return Convert.ToInt32(Scalar(InsertSql, cmd => SetParameters(cmd, entity)));
        }

        public void Update(T entity)
        {
            Execute(UpdateSql, cmd =>
            {
                SetParameters(cmd, entity);
                DbHelper.AddParam(cmd, "@Id", GetId(entity));
            });
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM " + TableName + " WHERE " + KeyColumn + " = @Id",
                cmd => DbHelper.AddParam(cmd, "@Id", id));
        }

        protected List<T> Query(string sql, Action<SqlCommand> bind)
        {
            return QueryAs(sql, bind, Map);
        }

        protected List<TOut> QueryAs<TOut>(string sql, Action<SqlCommand> bind, Func<SqlDataReader, TOut> map)
        {
            using (var conn = Factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (bind != null) bind(cmd);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = new List<TOut>();
                    while (reader.Read()) list.Add(map(reader));
                    return list;
                }
            }
        }

        protected object Scalar(string sql, Action<SqlCommand> bind)
        {
            using (var conn = Factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                bind(cmd);
                return cmd.ExecuteScalar();
            }
        }

        protected void Execute(string sql, Action<SqlCommand> bind)
        {
            using (var conn = Factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                bind(cmd);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
