using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class CourseInstanceDao : ICourseInstanceDao
    {
        private readonly IDbHelper _db;

        public CourseInstanceDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetAll()
        {
            return _db.ExecuteQuery(
                @"SELECT ci.Id, c.Name AS CourseName, c.Type AS CourseType, t.Name AS TeacherName,
                         ci.Semester, ci.TimeSlot, ci.Location
                  FROM CourseInstances ci
                  JOIN Courses c ON ci.CourseId = c.Id
                  JOIN Teachers t ON ci.TeacherId = t.Id
                  ORDER BY ci.Id");
        }

        public DataTable GetBySemester(string semester)
        {
            return _db.ExecuteQuery(
                @"SELECT ci.Id, c.Name AS CourseName, c.Type AS CourseType, t.Name AS TeacherName,
                         ci.Semester, ci.TimeSlot, ci.Location
                  FROM CourseInstances ci
                  JOIN Courses c ON ci.CourseId = c.Id
                  JOIN Teachers t ON ci.TeacherId = t.Id
                  WHERE ci.Semester = @Semester
                  ORDER BY ci.Id",
                new SqlParameter("@Semester", semester));
        }

        public DataRow GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                "SELECT Id, CourseId, TeacherId, Semester, TimeSlot, Location FROM CourseInstances WHERE Id = @Id",
                new SqlParameter("@Id", id));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int Insert(int courseId, int teacherId, string semester, string timeSlot, string location)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                @"INSERT INTO CourseInstances (CourseId, TeacherId, Semester, TimeSlot, Location)
                  VALUES (@CourseId, @TeacherId, @Semester, @TimeSlot, @Location);
                  SELECT SCOPE_IDENTITY();",
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@TeacherId", teacherId),
                new SqlParameter("@Semester", semester),
                new SqlParameter("@TimeSlot", timeSlot),
                new SqlParameter("@Location", location)));
        }

        public void Update(int id, int courseId, int teacherId, string semester, string timeSlot, string location)
        {
            _db.ExecuteNonQuery(
                @"UPDATE CourseInstances SET CourseId = @CourseId, TeacherId = @TeacherId,
                  Semester = @Semester, TimeSlot = @TimeSlot, Location = @Location WHERE Id = @Id",
                new SqlParameter("@Id", id),
                new SqlParameter("@CourseId", courseId),
                new SqlParameter("@TeacherId", teacherId),
                new SqlParameter("@Semester", semester),
                new SqlParameter("@TimeSlot", timeSlot),
                new SqlParameter("@Location", location));
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM CourseInstances WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
