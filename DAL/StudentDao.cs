using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class StudentDao : IStudentDao
    {
        private readonly IDbHelper _db;

        public StudentDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery(
                @"SELECT s.Id, s.StudentNo, s.Name, s.ClassId, c.Name AS ClassName
                  FROM Students s
                  JOIN Classes c ON s.ClassId = c.Id
                  ORDER BY s.Id");
        }

        public DataRow GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, StudentNo, Name, Password, ClassId FROM Students WHERE Id = @Id",
                new SqlParameter("@Id", id));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public bool Login(string studentNo, string password)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Password FROM Students WHERE StudentNo = @StudentNo",
                new SqlParameter("@StudentNo", studentNo));
            if (dt.Rows.Count == 0) return false;
            return PasswordHelper.Verify(password, dt.Rows[0]["Password"].ToString());
        }

        public DataRow GetByStudentNo(string studentNo)
        {
            var dt = _db.ExecuteQuery(
                @"SELECT s.Id, s.StudentNo, s.Name, s.ClassId, c.Name AS ClassName
                  FROM Students s
                  JOIN Classes c ON s.ClassId = c.Id
                  WHERE s.StudentNo = @StudentNo",
                new SqlParameter("@StudentNo", studentNo));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Insert(string studentNo, string name, string password, int classId)
        {
            var hashed = PasswordHelper.Hash(password);
            return Convert.ToInt32(_db.ExecuteScalar(
                @"INSERT INTO Students (StudentNo, Name, Password, ClassId)
                  VALUES (@StudentNo, @Name, @Password, @ClassId);
                  SELECT SCOPE_IDENTITY();",
                new SqlParameter("@StudentNo", studentNo),
                new SqlParameter("@Name", name),
                new SqlParameter("@Password", hashed),
                new SqlParameter("@ClassId", classId)));
        }

        public void Update(int id, string studentNo, string name, string password, int classId)
        {
            var hashed = string.IsNullOrEmpty(password) ? null : PasswordHelper.Hash(password);
            if (hashed == null)
            {
                _db.ExecuteNonQuery(
                    @"UPDATE Students SET StudentNo = @StudentNo, Name = @Name, ClassId = @ClassId
                      WHERE Id = @Id",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@StudentNo", studentNo),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@ClassId", classId));
            }
            else
            {
                _db.ExecuteNonQuery(
                    @"UPDATE Students SET StudentNo = @StudentNo, Name = @Name, Password = @Password, ClassId = @ClassId
                      WHERE Id = @Id",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@StudentNo", studentNo),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Password", hashed),
                    new SqlParameter("@ClassId", classId));
            }
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Students WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
