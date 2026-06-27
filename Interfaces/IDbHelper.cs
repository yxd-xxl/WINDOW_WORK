using System.Data;
using Microsoft.Data.SqlClient;

namespace SchoolSystem.Interfaces
{
    public interface IDbHelper
    {
        SqlConnection GetConnection();
        int ExecuteNonQuery(string sql, params SqlParameter[] parameters);
        object ExecuteScalar(string sql, params SqlParameter[] parameters);
        DataTable ExecuteQuery(string sql, params SqlParameter[] parameters);
    }
}
