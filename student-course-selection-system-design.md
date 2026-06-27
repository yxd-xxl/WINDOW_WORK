# 学生选课系统 — 需求分析与架构设计（初稿）

> 状态：grill 已完成，设计已定稿

## 1. 项目概述

WinForms 桌面应用，为计算机学院（软工 / 计科 / 大数据三个专业）提供学生选课功能。采用 ADO.NET 直连共享网络 SQL Server 数据库。

## 2. 用户角色

| 角色 | 职责 |
|------|------|
| 学生 | 浏览可选课程实例，提交选课（5 必修 + 2 选修），查看已选课程 |
| 教师 | 管理所授课程班级 |
| 管理员 | 管理教师和学生账户，设置课程必修/选修属性，排课 |

## 3. 核心实体

- **专业** — 软件工程、计算机科学、大数据
- **行政班级** — 如"计科2025级1班"，属于某个专业，人数 ≤100
- **学生** — 属于一个行政班级
- **教师** — 教授课程
- **课程** — 如"高等数学"，有必修/选修属性
- **课程实例（开课）** — 某课程在特定时间、地点、由某教师授课。学生选课的实际对象
- **选课记录** — 学生与课程实例的关联

## 4. 业务规则

### 4.1 选课约束

- 每位学生最多选 **7 门课**：**5 门必修 + 2 门选修**
- 必修/选修属性由管理员设置，对所有学生统一
- 无先修课程限制
- 无容量上限，不考虑选满

### 4.2 选课流程

- 学生在固定时间窗口内提交选课
- 课程实例在选课前已由管理员排定（时间、地点、教师固定）
- 学生看到的是确定的课程实例（已有时间地点教师）
- 选课时间结束后不允许退改
- **先到先得**，无抽签机制，无排队机制

### 4.3 教师约束

- 同一教师不能在同一时间上不同课程
- 不同班级若时间冲突，设置不同上课地点（由管理员排课时处理）

## 5. 数据规模

| 维度 | 规模 |
|------|------|
| 专业数 | 3 |
| 每班人数 | ≤100 |
| 并发选课 | 不考虑 |
| 总量级 | 百到千级 |

## 6. 技术选型

| 层面 | 选择 |
|------|------|
| 客户端 | WinForms 桌面应用 |
| IDE | Visual Studio |
| 数据库 | SQL Server LocalDB |
| 数据访问 | ADO.NET 直连 |
| 部署模式 | 单机 LocalDB |

## 7. DAL 层设计

两层架构，DAL 封装全部数据库操作。

### 7.1 DbHelper

统一管理连接字符串读取和 `SqlConnection` 创建。

### 7.2 DAO 类

| DAO 类 | 方法 |
|------|------|
| `StudentDao` | GetAll, GetById, Insert, Update, Delete, Login |
| `TeacherDao` | GetAll, GetById, Insert, Update, Delete, Login |
| `AdminDao` | Login |
| `MajorDao` | GetAll |
| `ClassDao` | GetAll, GetByMajorId |
| `CourseDao` | GetAll, Insert, Update, Delete |
| `CourseInstanceDao` | GetAll, GetBySemester, Insert, Update, Delete |
| `EnrollmentDao` | Enroll, GetByStudentId, CountByStudentId, Delete |

---

## 8. 窗体结构

| 窗体 | 角色 | 说明 |
|------|------|------|
| `LoginForm` | 公共 | 角色下拉框 + 账号密码，按角色跳转 |
| `StudentMainForm` | 学生 | 浏览可选课程、提交选课、查看已选 |
| `TeacherMainForm` | 教师 | 查看所授课程 |
| `AdminMainForm` | 管理员 | 管理入口 |
| `StudentManageForm` | 管理员 | 增删改查学生 |
| `TeacherManageForm` | 管理员 | 增删改查教师 |
| `CourseManageForm` | 管理员 | 课程列表，设必修/选修 |
| `ScheduleForm` | 管理员 | 排课：课程→教师+时间+地点 |

## 8. 数据库表结构

### 8.1 Majors（专业）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `Name` | NVARCHAR(50), NOT NULL | 软件工程 / 计科 / 大数据 |

### 8.2 Classes（行政班级）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `Name` | NVARCHAR(50), NOT NULL | 如"计科2025级1班" |
| `MajorId` | INT, FK → Majors.Id | 所属专业 |

### 8.3 Students（学生）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `StudentNo` | NVARCHAR(20), NOT NULL, UNIQUE | 学号，登录用 |
| `Name` | NVARCHAR(50), NOT NULL | 姓名 |
| `Password` | NVARCHAR(128), NOT NULL | 密码，哈希存储 |
| `ClassId` | INT, FK → Classes.Id | 所属行政班级 |

### 8.4 Teachers（教师）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `TeacherNo` | NVARCHAR(20), NOT NULL, UNIQUE | 工号，登录用 |
| `Name` | NVARCHAR(50), NOT NULL | 姓名 |
| `Password` | NVARCHAR(128), NOT NULL | 密码，哈希存储 |

### 8.5 Courses（课程）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `Name` | NVARCHAR(100), NOT NULL | 如"高等数学" |
| `Type` | NVARCHAR(10), NOT NULL | `Required` / `Elective` |

### 8.6 CourseInstances（课程实例 / 开课）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `CourseId` | INT, FK → Courses.Id | 所属课程 |
| `TeacherId` | INT, FK → Teachers.Id | 授课教师 |
| `Semester` | NVARCHAR(20), NOT NULL | 如"2025-2026-2" |
| `TimeSlot` | NVARCHAR(50), NOT NULL | 如"周一 1-2节" |
| `Location` | NVARCHAR(50), NOT NULL | 如"教学楼A201" |

### 8.7 Enrollments（选课记录）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `StudentId` | INT, FK → Students.Id | 学生 |
| `CourseInstanceId` | INT, FK → CourseInstances.Id | 选的课 |
| `EnrolledAt` | DATETIME, NOT NULL, DEFAULT GETDATE() | 选课时间 |
| | UNIQUE(StudentId, CourseInstanceId) | 防重复选课 |

### 8.8 Admins（管理员）

| 列名 | 类型 | 说明 |
|------|------|------|
| `Id` | INT, PK, IDENTITY | 自增主键 |
| `Username` | NVARCHAR(50), NOT NULL, UNIQUE | 登录名 |
| `Password` | NVARCHAR(128), NOT NULL | 密码，哈希存储 |

---

## 9. 项目结构

```
SchoolSystem/
├── DAL/
│   ├── DbHelper.cs
│   ├── StudentDao.cs
│   ├── TeacherDao.cs
│   ├── AdminDao.cs
│   ├── MajorDao.cs
│   ├── ClassDao.cs
│   ├── CourseDao.cs
│   ├── CourseInstanceDao.cs
│   └── EnrollmentDao.cs
├── Forms/
│   ├── LoginForm.cs
│   ├── StudentMainForm.cs
│   ├── TeacherMainForm.cs
│   ├── AdminMainForm.cs
│   ├── StudentManageForm.cs
│   ├── TeacherManageForm.cs
│   ├── CourseManageForm.cs
│   └── ScheduleForm.cs
└── App.config
```

## 10. 数据库信息

| 项目 | 值 |
|------|-----|
| 数据库类型 | SQL Server LocalDB |
| 实例名 | `(localdb)\MSSQLLocalDB` |
| 数据库名 | `SchoolDB` |
| 认证方式 | Integrated Security（Windows 集成认证） |
| 连接字符串 | `Server=(localdb)\MSSQLLocalDB;Database=SchoolDB;Integrated Security=True;` |
| 初始化脚本 | `init-db.sql`（首次使用需执行一次） |

## 11. 默认账号

| 角色 | 账号 | 密码 | 说明 |
|------|------|------|------|
| 管理员 | `admin` | `admin123` | 预置种子数据 |

学生和教师账号需要管理员登录后在管理界面手动创建。
