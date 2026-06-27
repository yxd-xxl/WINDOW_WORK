using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class ClassDao : IClassDao
    {
        private readonly IDbHelper _db;

        public ClassDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery("SELECT Id, Name, MajorId FROM Classes ORDER BY Id");
        }

        public DataTable GetByMajorId(int majorId)
        {
            return _db.ExecuteQuery(
                "SELECT Id, Name, MajorId FROM Classes WHERE MajorId = @MajorId ORDER BY Id",
                new SqlParameter("@MajorId", majorId));
        }

        public int Insert(string name, int majorId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Classes (Name, MajorId) VALUES (@Name, @MajorId); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@Name", name),
                new SqlParameter("@MajorId", majorId)));
        }

        public void Update(int id, string name, int majorId)
        {
            _db.ExecuteNonQuery(
                "UPDATE Classes SET Name = @Name, MajorId = @MajorId WHERE Id = @Id",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", name),
                new SqlParameter("@MajorId", majorId));
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Classes WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
