using Microsoft.Data.SqlClient;
using SchoolSystem.DAL;
using SchoolSystem.Interfaces;
using Xunit;

namespace SchoolSystem.Tests
{
    public class EnrollmentDaoTests
    {
        private const string ConnStr = @"Server=(localdb)\MSSQLLocalDB;Database=SchoolDB_Test;Integrated Security=True;";
        private const string MasterConnStr = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;";
        private static readonly object DbInitLock = new();
        private static bool _dbInitialized;

        private readonly IDbHelper _db;
        private readonly IEnrollmentDao _dao;

        public EnrollmentDaoTests()
        {
            EnsureTestDatabase();
            _db = new DbHelper(ConnStr);
            _dao = new EnrollmentDao(_db);
        }

        private static void EnsureTestDatabase()
        {
            if (_dbInitialized) return;
            lock (DbInitLock)
            {
                if (_dbInitialized) return;

                // Create database if not exists
                using (var conn = new SqlConnection(MasterConnStr))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "IF DB_ID('SchoolDB_Test') IS NULL CREATE DATABASE [SchoolDB_Test]", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Create tables
                using (var conn = new SqlConnection(ConnStr))
                {
                    conn.Open();
                    var createTables = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Majors' AND xtype='U')
                        CREATE TABLE Majors (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Name NVARCHAR(50) NOT NULL
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Classes' AND xtype='U')
                        CREATE TABLE Classes (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Name NVARCHAR(50) NOT NULL,
                            MajorId INT NOT NULL FOREIGN KEY REFERENCES Majors(Id)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
                        CREATE TABLE Students (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            StudentNo NVARCHAR(20) NOT NULL UNIQUE,
                            Name NVARCHAR(50) NOT NULL,
                            Password NVARCHAR(128) NOT NULL,
                            ClassId INT NOT NULL FOREIGN KEY REFERENCES Classes(Id)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Teachers' AND xtype='U')
                        CREATE TABLE Teachers (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            TeacherNo NVARCHAR(20) NOT NULL UNIQUE,
                            Name NVARCHAR(50) NOT NULL,
                            Password NVARCHAR(128) NOT NULL
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Courses' AND xtype='U')
                        CREATE TABLE Courses (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Name NVARCHAR(100) NOT NULL,
                            Type NVARCHAR(10) NOT NULL CHECK (Type IN ('Required', 'Elective'))
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CourseInstances' AND xtype='U')
                        CREATE TABLE CourseInstances (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            CourseId INT NOT NULL FOREIGN KEY REFERENCES Courses(Id),
                            TeacherId INT NOT NULL FOREIGN KEY REFERENCES Teachers(Id),
                            Semester NVARCHAR(20) NOT NULL,
                            TimeSlot NVARCHAR(50) NOT NULL,
                            Location NVARCHAR(50) NOT NULL
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Enrollments' AND xtype='U')
                        CREATE TABLE Enrollments (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(Id),
                            CourseInstanceId INT NOT NULL FOREIGN KEY REFERENCES CourseInstances(Id),
                            EnrolledAt DATETIME NOT NULL DEFAULT GETDATE(),
                            CONSTRAINT UQ_Student_CourseInstance UNIQUE(StudentId, CourseInstanceId)
                        );
                    ";

                    foreach (var statement in createTables.Split(";\r\n", StringSplitOptions.RemoveEmptyEntries))
                    {
                        var trimmed = statement.Trim();
                        if (!string.IsNullOrEmpty(trimmed))
                        {
                            using (var cmd = new SqlCommand(trimmed, conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                _dbInitialized = true;
            }
        }

        // ==================== Helper Methods ====================

        private int InsertMajor(string name)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Majors (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@Name", name)));
        }

        private int InsertClass(string name, int majorId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Classes (Name, MajorId) VALUES (@Name, @MajorId); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@Name", name),
                new SqlParameter("@MajorId", majorId)));
        }

        private int InsertStudent(string studentNo, string name, string password, int classId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Students (StudentNo, Name, Password, ClassId) VALUES (@StudentNo, @Name, @Password, @ClassId); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@StudentNo", studentNo),
                new SqlParameter("@Name", name),
                new SqlParameter("@Password", PasswordHelper.Hash(password)),
                new SqlParameter("@ClassId", classId)));
        }

        private int InsertTeacher(string teacherNo, string name, string password)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Teachers (TeacherNo, Name, Password) VALUES (@TeacherNo, @Name, @Password); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@TeacherNo", teacherNo),
                new SqlParameter("@Name", name),
                new SqlParameter("@Password", PasswordHelper.Hash(password))));
        }

        private int InsertCourse(string name, string type)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "INSERT INTO Courses (Name, Type) VALUES (@Name, @Type); SELECT SCOPE_IDENTITY();",
                new SqlParameter("@Name", name),
                new SqlParameter("@Type", type)));
        }

        private int InsertCourseInstance(int courseId, int teacherId, string semester, string timeSlot, string location)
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

        private int GetEnrollmentId(int studentId, int courseInstanceId)
        {
            return Convert.ToInt32(_db.ExecuteScalar(
                "SELECT Id FROM Enrollments WHERE StudentId = @StudentId AND CourseInstanceId = @CourseInstanceId",
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@CourseInstanceId", courseInstanceId)));
        }

        private void DeleteEnrollment(int enrollmentId)
        {
            _db.ExecuteNonQuery("DELETE FROM Enrollments WHERE Id = @Id",
                new SqlParameter("@Id", enrollmentId));
        }

        private void DeleteEnrollmentByFK(int studentId, int courseInstanceId)
        {
            _db.ExecuteNonQuery(
                "DELETE FROM Enrollments WHERE StudentId = @StudentId AND CourseInstanceId = @CourseInstanceId",
                new SqlParameter("@StudentId", studentId),
                new SqlParameter("@CourseInstanceId", courseInstanceId));
        }

        private void DeleteStudent(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Students WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        private void DeleteClass(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Classes WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        private void DeleteMajor(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Majors WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        private void DeleteTeacher(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Teachers WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        private void DeleteCourse(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Courses WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        private void DeleteCourseInstance(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM CourseInstances WHERE Id = @Id", new SqlParameter("@Id", id));
        }

        // ==================== Tests ====================

        [Fact]
        public void Enroll_StudentWithinLimits_Succeeds()
        {
            int majorId = 0, classId = 0, studentId = 0;
            int teacherId = 0, courseId = 0, courseInstanceId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("EnrollTest_Major");
                classId = InsertClass("EnrollTest_Class", majorId);
                studentId = InsertStudent("S_EnrollSucceeds", "Enroll Student", "pass123", classId);
                teacherId = InsertTeacher("T_EnrollSucceeds", "Enroll Teacher", "pass123");
                courseId = InsertCourse("EnrollTest_Course", "Required");
                courseInstanceId = InsertCourseInstance(courseId, teacherId, "2024F", "Mon 8-10", "Room101");

                // Act
                var result = _dao.Enroll(studentId, courseInstanceId);

                // Assert
                Assert.True(result);
                Assert.Equal(1, _dao.CountByStudentId(studentId));
            }
            finally
            {
                if (studentId > 0 && courseInstanceId > 0) DeleteEnrollmentByFK(studentId, courseInstanceId);
                if (studentId > 0) DeleteStudent(studentId);
                if (courseInstanceId > 0) DeleteCourseInstance(courseInstanceId);
                if (courseId > 0) DeleteCourse(courseId);
                if (teacherId > 0) DeleteTeacher(teacherId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Enroll_DuplicateEnrollment_Throws()
        {
            int majorId = 0, classId = 0, studentId = 0;
            int teacherId = 0, courseId = 0, courseInstanceId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("DupEnroll_Major");
                classId = InsertClass("DupEnroll_Class", majorId);
                studentId = InsertStudent("S_DupEnroll", "Dup Student", "pass123", classId);
                teacherId = InsertTeacher("T_DupEnroll", "Dup Teacher", "pass123");
                courseId = InsertCourse("DupEnroll_Course", "Required");
                courseInstanceId = InsertCourseInstance(courseId, teacherId, "2024F", "Mon 8-10", "Room101");

                // Enroll once (should succeed)
                _dao.Enroll(studentId, courseInstanceId);

                // Act & Assert - second enrollment should throw due to UNIQUE constraint
                Assert.Throws<SqlException>(() => _dao.Enroll(studentId, courseInstanceId));
            }
            finally
            {
                if (studentId > 0 && courseInstanceId > 0) DeleteEnrollmentByFK(studentId, courseInstanceId);
                if (studentId > 0) DeleteStudent(studentId);
                if (courseInstanceId > 0) DeleteCourseInstance(courseInstanceId);
                if (courseId > 0) DeleteCourse(courseId);
                if (teacherId > 0) DeleteTeacher(teacherId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void CountByStudentId_ReturnsCorrectCount()
        {
            int majorId = 0, classId = 0, studentId = 0;
            int teacherId = 0, courseId = 0, courseInstanceId1 = 0, courseInstanceId2 = 0;
            try
            {
                // Arrange - create student and two course instances
                majorId = InsertMajor("Count_Major");
                classId = InsertClass("Count_Class", majorId);
                studentId = InsertStudent("S_Count", "Count Student", "pass123", classId);
                teacherId = InsertTeacher("T_Count", "Count Teacher", "pass123");
                courseId = InsertCourse("Count_Course", "Required");
                courseInstanceId1 = InsertCourseInstance(courseId, teacherId, "2024F", "Mon 8-10", "Room101");
                courseInstanceId2 = InsertCourseInstance(courseId, teacherId, "2024F", "Tue 10-12", "Room202");

                _dao.Enroll(studentId, courseInstanceId1);
                _dao.Enroll(studentId, courseInstanceId2);

                // Act
                var count = _dao.CountByStudentId(studentId);

                // Assert
                Assert.Equal(2, count);
            }
            finally
            {
                if (studentId > 0)
                {
                    if (courseInstanceId2 > 0) DeleteEnrollmentByFK(studentId, courseInstanceId2);
                    if (courseInstanceId1 > 0) DeleteEnrollmentByFK(studentId, courseInstanceId1);
                }
                if (studentId > 0) DeleteStudent(studentId);
                if (courseInstanceId2 > 0) DeleteCourseInstance(courseInstanceId2);
                if (courseInstanceId1 > 0) DeleteCourseInstance(courseInstanceId1);
                if (courseId > 0) DeleteCourse(courseId);
                if (teacherId > 0) DeleteTeacher(teacherId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void CountByStudentIdAndType_FiltersByType()
        {
            int majorId = 0, classId = 0, studentId = 0;
            int teacherId = 0, requiredCourseId = 0, electiveCourseId = 0;
            int requiredInstanceId = 0, electiveInstanceId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("CountType_Major");
                classId = InsertClass("CountType_Class", majorId);
                studentId = InsertStudent("S_CountType", "Type Student", "pass123", classId);
                teacherId = InsertTeacher("T_CountType", "Type Teacher", "pass123");
                requiredCourseId = InsertCourse("RequiredCourse", "Required");
                electiveCourseId = InsertCourse("ElectiveCourse", "Elective");
                requiredInstanceId = InsertCourseInstance(requiredCourseId, teacherId, "2024F", "Mon 8-10", "Room101");
                electiveInstanceId = InsertCourseInstance(electiveCourseId, teacherId, "2024F", "Tue 10-12", "Room202");

                _dao.Enroll(studentId, requiredInstanceId);
                _dao.Enroll(studentId, electiveInstanceId);

                // Act
                var requiredCount = _dao.CountByStudentIdAndType(studentId, "Required");
                var electiveCount = _dao.CountByStudentIdAndType(studentId, "Elective");

                // Assert
                Assert.Equal(1, requiredCount);
                Assert.Equal(1, electiveCount);
            }
            finally
            {
                if (studentId > 0)
                {
                    if (electiveInstanceId > 0) DeleteEnrollmentByFK(studentId, electiveInstanceId);
                    if (requiredInstanceId > 0) DeleteEnrollmentByFK(studentId, requiredInstanceId);
                }
                if (studentId > 0) DeleteStudent(studentId);
                if (electiveInstanceId > 0) DeleteCourseInstance(electiveInstanceId);
                if (requiredInstanceId > 0) DeleteCourseInstance(requiredInstanceId);
                if (requiredCourseId > 0) DeleteCourse(requiredCourseId);
                if (electiveCourseId > 0) DeleteCourse(electiveCourseId);
                if (teacherId > 0) DeleteTeacher(teacherId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Delete_RemovesEnrollment()
        {
            int majorId = 0, classId = 0, studentId = 0;
            int teacherId = 0, courseId = 0, courseInstanceId = 0;
            int enrollmentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("Delete_Major");
                classId = InsertClass("Delete_Class", majorId);
                studentId = InsertStudent("S_Delete", "Delete Student", "pass123", classId);
                teacherId = InsertTeacher("T_Delete", "Delete Teacher", "pass123");
                courseId = InsertCourse("Delete_Course", "Required");
                courseInstanceId = InsertCourseInstance(courseId, teacherId, "2024F", "Mon 8-10", "Room101");

                _dao.Enroll(studentId, courseInstanceId);
                enrollmentId = GetEnrollmentId(studentId, courseInstanceId);
                Assert.Equal(1, _dao.CountByStudentId(studentId));

                // Act
                _dao.Delete(enrollmentId);

                // Assert
                Assert.Equal(0, _dao.CountByStudentId(studentId));
            }
            finally
            {
                // Enrollment already deleted; clean up the rest
                if (studentId > 0 && courseInstanceId > 0) DeleteEnrollmentByFK(studentId, courseInstanceId);
                if (studentId > 0) DeleteStudent(studentId);
                if (courseInstanceId > 0) DeleteCourseInstance(courseInstanceId);
                if (courseId > 0) DeleteCourse(courseId);
                if (teacherId > 0) DeleteTeacher(teacherId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }
    }
}
