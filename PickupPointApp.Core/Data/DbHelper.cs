using System;
using Microsoft.Data.SqlClient;

namespace PickupPointApp.Core.Data
{
    public static class DbHelper
    {
        public static void AddParam(SqlCommand cmd, string name, object value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        public static int? GetNullableInt(SqlDataReader r, int index)
        {
            return r.IsDBNull(index) ? (int?)null : r.GetInt32(index);
        }

        public static DateTime? GetNullableDateTime(SqlDataReader r, int index)
        {
            return r.IsDBNull(index) ? (DateTime?)null : r.GetDateTime(index);
        }
    }
}
