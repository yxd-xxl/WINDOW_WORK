using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SchoolSystem.Interfaces;

namespace SchoolSystem.DAL
{
    public class EnrollmentDao : IEnrollmentDao
    {
        private readonly IDbHelper _db;

        public EnrollmentDao(IDbHelper db)
        {
            _db = db;
        }

        public DataTable GetByStudentId(int studentId)
        {
            return _db.ExecuteQuery(
                @"SELECT e.Id, ci.Id AS CourseInstanceId, c.Name AS CourseName, c.Type AS CourseType,
                         t.Name AS TeacherName, ci.TimeSlot, ci.Location, e.EnrolledAt
                  FROM Enrollments e
                  JOIN CourseInstances ci ON e.CourseInstanceId = ci.Id
                  JOIN Courses c ON ci.CourseId = c.Id
                  JOIN Teachers t ON ci.TeacherId = t.Id
                  WHERE e.StudentId = @StudentId
                  ORDER BY e.EnrolledAt",
                new SqlParameter("@StudentId", studentId));
        }

        public int CountByStudentId(int studentId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId",
                new SqlParameter("@StudentId", studentId)));
        }

        public int CountByStudentIdAndType(int studentId, string courseType)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                @"SELECT COUNT(*) FROM Enrollments e
                  JOIN CourseInstances ci ON e.CourseInstanceId = ci.Id
                  JOIN Courses c ON ci.CourseId = c.Id
                  WHERE e.StudentId = @StudentId AND c.Type = @CourseType",
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@CourseType", courseType)));
        }

        public bool Enroll(int studentId, int courseInstanceId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                @"INSERT INTO Enrollments (StudentId, CourseInstanceId)
                  VALUES (@StudentId, @CourseInstanceId);
                  SELECT SCOPE_IDENTITY();",
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@CourseInstanceId", courseInstanceId))) > 0;
        }

        public void Delete(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Enrollments WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
