using Microsoft.Data.SqlClient;
using SchoolSystem.DAL;
using SchoolSystem.Interfaces;
using Xunit;

namespace SchoolSystem.Tests
{
    public class StudentDaoTests
    {
        private const string ConnStr = @"Server=(localdb)\MSSQLLocalDB;Database=SchoolDB_Test;Integrated Security=True;";
        private const string MasterConnStr = @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;";
        private static readonly object DbInitLock = new();
        private static bool _dbInitialized;

        private readonly IDbHelper _db;
        private readonly IStudentDao _dao;

        public StudentDaoTests()
        {
            EnsureTestDatabase();
            _db = new DbHelper(ConnStr);
            _dao = new StudentDao(_db);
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

        // ==================== Tests ====================

        [Fact]
        public void Insert_And_GetByStudentNo_ReturnsCorrectStudent()
        {
            int majorId = 0, classId = 0, studentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("InsertTest_Major");
                classId = InsertClass("InsertTest_Class", majorId);
                studentId = _dao.Insert("S2019001", "Zhang San", "secret", classId);

                // Act
                var row = _dao.GetByStudentNo("S2019001");

                // Assert
                Assert.NotNull(row);
                Assert.Equal(studentId, (int)row["Id"]);
                Assert.Equal("S2019001", row["StudentNo"].ToString());
                Assert.Equal("Zhang San", row["Name"].ToString());
                Assert.Equal(classId, (int)row["ClassId"]);
                Assert.Equal("InsertTest_Class", row["ClassName"].ToString());
            }
            finally
            {
                if (studentId > 0) DeleteStudent(studentId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Login_WithCorrectPassword_ReturnsTrue()
        {
            int majorId = 0, classId = 0, studentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("LoginTest_Major");
                classId = InsertClass("LoginTest_Class", majorId);
                studentId = _dao.Insert("S_Login", "Login Student", "rightpassword", classId);

                // Act
                var result = _dao.Login("S_Login", "rightpassword");

                // Assert
                Assert.True(result);
            }
            finally
            {
                if (studentId > 0) DeleteStudent(studentId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Login_WithWrongPassword_ReturnsFalse()
        {
            int majorId = 0, classId = 0, studentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("LoginWrong_Major");
                classId = InsertClass("LoginWrong_Class", majorId);
                studentId = _dao.Insert("S_LoginWrong", "Wrong Student", "correctpass", classId);

                // Act
                var result = _dao.Login("S_LoginWrong", "wrongpass");

                // Assert
                Assert.False(result);
            }
            finally
            {
                if (studentId > 0) DeleteStudent(studentId);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Update_ChangesStudentInfo()
        {
            int majorId = 0, classId = 0, classId2 = 0, studentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("UpdateTest_Major");
                classId = InsertClass("UpdateTest_ClassA", majorId);
                classId2 = InsertClass("UpdateTest_ClassB", majorId);
                studentId = _dao.Insert("S_Update", "Old Name", "oldpass", classId);

                // Act - update name, password, studentNo, and class
                _dao.Update(studentId, "S_UpdateNew", "New Name", "newpass", classId2);

                // Assert
                var row = _dao.GetByStudentNo("S_UpdateNew");
                Assert.NotNull(row);
                Assert.Equal(studentId, (int)row["Id"]);
                Assert.Equal("New Name", row["Name"].ToString());
                Assert.Equal(classId2, (int)row["ClassId"]);

                // Verify old password no longer works
                Assert.False(_dao.Login("S_UpdateNew", "oldpass"));
                // Verify new password works (Login uses GetByStudentNo which gets the student by no)
                var loginResult = _dao.Login("S_UpdateNew", "newpass");
                Assert.True(loginResult);
            }
            finally
            {
                if (studentId > 0) DeleteStudent(studentId);
                if (classId2 > 0) DeleteClass(classId2);
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }

        [Fact]
        public void Delete_RemovesStudent()
        {
            int majorId = 0, classId = 0, studentId = 0;
            try
            {
                // Arrange
                majorId = InsertMajor("DeleteStudent_Major");
                classId = InsertClass("DeleteStudent_Class", majorId);
                studentId = _dao.Insert("S_DeleteMe", "To Delete", "pass", classId);

                // Verify student exists
                Assert.NotNull(_dao.GetByStudentNo("S_DeleteMe"));

                // Act
                _dao.Delete(studentId);

                // Assert
                Assert.Null(_dao.GetByStudentNo("S_DeleteMe"));
            }
            finally
            {
                // Student may already be deleted; try delete just in case
                if (studentId > 0)
                {
                    try { DeleteStudent(studentId); } catch { /* already deleted */ }
                }
                if (classId > 0) DeleteClass(classId);
                if (majorId > 0) DeleteMajor(majorId);
            }
        }
    }
}
