using Microsoft.Data.SqlClient;

namespace PickupPointApp.Core.Data
{
    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
