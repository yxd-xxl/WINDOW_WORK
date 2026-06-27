using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class AdminDao : IAdminDao
    {
        private readonly IDbHelper _db;

        public AdminDao(IDbHelper db)
        {
            _db = db;
        }

        public bool Login(string username, string password)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Password FROM Admins WHERE Username = @Username",
                new SqlParameter("@Username", username));
            if (dt.Rows.Count == 0) return false;
            return PasswordHelper.Verify(password, dt.Rows[0]["Password"].ToString());
        }
    }
}
