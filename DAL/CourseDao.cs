using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class CourseDao : ICourseDao
    {
        private readonly IDbHelper _db;

        public CourseDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery("SELECT Id, Name, Type FROM Courses ORDER BY Id");
        }

        public DataRow GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, Name, Type FROM Courses WHERE Id = @Id",
                new SqlParameter("@Id", id));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public DataTable GetByType(string type)
        {
            return _db.ExecuteQuery(
                "SELECT Id, Name, Type FROM Courses WHERE Type = @Type ORDER BY Id",
                new SqlParameter("@Type", type));
        }

        public int Insert(string name, string type)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Courses (Name, Type) VALUES (@Name, @Type); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@Name", name),
                new SqlParameter("@Type", type)));
        }

        public void Update(int id, string name, string type)
        {
            _db.ExecuteNonQuery(
                "UPDATE Courses SET Name = @Name, Type = @Type WHERE Id = @Id",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", name),
                new SqlParameter("@Type", type));
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Courses WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
