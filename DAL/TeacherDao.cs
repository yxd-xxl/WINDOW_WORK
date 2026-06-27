using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class TeacherDao : ITeacherDao
    {
        private readonly IDbHelper _db;

        public TeacherDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery("SELECT Id, TeacherNo, Name FROM Teachers ORDER BY Id");
        }

        public DataRow GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, TeacherNo, Name, Password FROM Teachers WHERE Id = @Id",
                new SqlParameter("@Id", id));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public bool Login(string teacherNo, string password)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Password FROM Teachers WHERE TeacherNo = @TeacherNo",
                new SqlParameter("@TeacherNo", teacherNo));
            if (dt.Rows.Count == 0) return false;
            return PasswordHelper.Verify(password, dt.Rows[0]["Password"].ToString());
        }

        public DataRow GetByTeacherNo(string teacherNo)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, TeacherNo, Name FROM Teachers WHERE TeacherNo = @TeacherNo",
                new SqlParameter("@TeacherNo", teacherNo));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Insert(string teacherNo, string name, string password)
        {
            var hashed = PasswordHelper.Hash(password);
            return Convert.ToInt32(_db.ExecuteScalar(
                @"INSERT INTO Teachers (TeacherNo, Name, Password)
                  VALUES (@TeacherNo, @Name, @Password);
                  SELECT SCOPE_IDENTITY();",
                new SqlParameter("@TeacherNo", teacherNo),
                new SqlParameter("@Name", name),
                new SqlParameter("@Password", hashed)));
        }

        public void Update(int id, string teacherNo, string name, string password)
        {
            var hashed = string.IsNullOrEmpty(password) ? null : PasswordHelper.Hash(password);
            if (hashed == null)
            {
                _db.ExecuteNonQuery(
                    @"UPDATE Teachers SET TeacherNo = @TeacherNo, Name = @Name
                      WHERE Id = @Id",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@TeacherNo", teacherNo),
                    new SqlParameter("@Name", name));
            }
            else
            {
                _db.ExecuteNonQuery(
                    @"UPDATE Teachers SET TeacherNo = @TeacherNo, Name = @Name, Password = @Password
                      WHERE Id = @Id",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@TeacherNo", teacherNo),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Password", hashed));
            }
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Teachers WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
