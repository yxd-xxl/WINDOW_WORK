-- 学生选课系统 - 数据库初始化脚本
-- 目标: SQL Server LocalDB

-- 创建数据库
IF DB_ID('SchoolDB') IS NULL
    CREATE DATABASE SchoolDB;
GO

USE SchoolDB;
GO

-- 1. Majors 专业表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Majors' AND xtype='U')
CREATE TABLE Majors (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

-- 2. Classes 行政班级表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Classes' AND xtype='U')
CREATE TABLE Classes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    MajorId INT NOT NULL FOREIGN KEY REFERENCES Majors(Id)
);

-- 3. Students 学生表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentNo NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(50) NOT NULL,
    Password NVARCHAR(128) NOT NULL,
    ClassId INT NOT NULL FOREIGN KEY REFERENCES Classes(Id)
);

-- 4. Teachers 教师表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Teachers' AND xtype='U')
CREATE TABLE Teachers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TeacherNo NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(50) NOT NULL,
    Password NVARCHAR(128) NOT NULL
);

-- 5. Courses 课程表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Courses' AND xtype='U')
CREATE TABLE Courses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Type NVARCHAR(10) NOT NULL CHECK (Type IN ('Required', 'Elective'))
);

-- 6. CourseInstances 课程实例表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CourseInstances' AND xtype='U')
CREATE TABLE CourseInstances (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CourseId INT NOT NULL FOREIGN KEY REFERENCES Courses(Id),
    TeacherId INT NOT NULL FOREIGN KEY REFERENCES Teachers(Id),
    Semester NVARCHAR(20) NOT NULL,
    TimeSlot NVARCHAR(50) NOT NULL,
    Location NVARCHAR(50) NOT NULL
);

-- 7. Enrollments 选课记录表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Enrollments' AND xtype='U')
CREATE TABLE Enrollments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Students(Id),
    CourseInstanceId INT NOT NULL FOREIGN KEY REFERENCES CourseInstances(Id),
    EnrolledAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Student_CourseInstance UNIQUE(StudentId, CourseInstanceId)
);

-- 8. Admins 管理员表
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Admins' AND xtype='U')
CREATE TABLE Admins (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(128) NOT NULL
);

-- Seed: 专业
IF NOT EXISTS (SELECT 1 FROM Majors)
BEGIN
    INSERT INTO Majors (Name) VALUES (N'软件工程');
    INSERT INTO Majors (Name) VALUES (N'计算机科学');
    INSERT INTO Majors (Name) VALUES (N'大数据');
END;

-- Seed: 默认管理员
IF NOT EXISTS (SELECT 1 FROM Admins WHERE Username = 'admin')
BEGIN
    INSERT INTO Admins (Username, Password) VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9');
END;

-- Seed: 班级
IF NOT EXISTS (SELECT 1 FROM Classes)
BEGIN
    INSERT INTO Classes (Name, MajorId) VALUES (N'计科2025级1班', (SELECT Id FROM Majors WHERE Name = N'计算机科学'));
    INSERT INTO Classes (Name, MajorId) VALUES (N'软工2025级1班', (SELECT Id FROM Majors WHERE Name = N'软件工程'));
    INSERT INTO Classes (Name, MajorId) VALUES (N'大数据2025级1班', (SELECT Id FROM Majors WHERE Name = N'大数据'));
END;

-- Seed: 示例课程
IF NOT EXISTS (SELECT 1 FROM Courses)
BEGIN
    INSERT INTO Courses (Name, Type) VALUES (N'高等数学', 'Required');
    INSERT INTO Courses (Name, Type) VALUES (N'线性代数', 'Required');
    INSERT INTO Courses (Name, Type) VALUES (N'大学英语', 'Required');
    INSERT INTO Courses (Name, Type) VALUES (N'Python程序设计', 'Elective');
    INSERT INTO Courses (Name, Type) VALUES (N'人工智能导论', 'Elective');
END;

-- Seed: 示例教师
IF NOT EXISTS (SELECT 1 FROM Teachers)
BEGIN
    INSERT INTO Teachers (TeacherNo, Name, Password) VALUES ('T001', N'王教授', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9');
    INSERT INTO Teachers (TeacherNo, Name, Password) VALUES ('T002', N'李讲师', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9');
END;
GO
