# 学生选课系统 — 项目方案文档

## 1. 项目背景

高校计算机学院的选课管理场景中，涉及多个专业（软件工程、计算机科学、大数据）、多种课程类型（必修/选修）、多位教师和几百名学生。管理员需要手动协调课程安排、教师时间和教室资源，学生需要在固定时间窗口内完成选课。现有的人工管理方式效率低下，容易出现排课冲突和信息遗漏。

针对这一需求，本项目开发了一个轻量级的 Windows 桌面选课管理系统，面向三类用户角色（学生、教师、管理员），覆盖课程管理、选课约束、排课管理等核心业务流程。

## 2. 功能需求分析

### 2.1 用户角色与功能

| 角色 | 功能 |
|------|------|
| 学生 | 浏览可选课程实例、提交选课（5必修+2选修约束）、查看已选课程、退课 |
| 教师 | 查看所授课程的选课情况 |
| 管理员 | 管理学生账户、管理教师账户、管理课程（设置必修/选修属性）、管理班级和专业、排课管理、CSV批量导入学生 |

### 2.2 业务规则

- 每位学生最多选 7 门课：5 门必修 + 2 门选修
- 必修/选修属性由管理员统一设置
- 先到先得策略，无抽签和排队机制
- 数据库约束 UNIQUE(StudentId, CourseInstanceId) 防止重复选课
- 同一教师不能在同一时间上不同课程

### 2.3 数据规模

| 维度 | 规模 |
|------|------|
| 专业数 | 3 |
| 每班人数 | ≤100 |
| 总量级 | 百到千级 |

## 3. 技术选型理由

| 层面 | 选择 | 理由 |
|------|------|------|
| 客户端 | WinForms (.NET 9.0) | 课程技术要求；开发效率高；控件丰富 |
| 数据库 | SQL Server LocalDB | 免安装、单机运行、与ADO.NET无缝集成 |
| 数据访问 | ADO.NET 直连 | 课程重点技术；参数化查询防注入；手动控制SQL |
| 架构模式 | 接口隔离 + 依赖注入 | 支持TDD测试；DAO层可Mock；便于扩展 |
| 安全 | SHA256密码哈希 | 单向不可逆；防止明文泄露 |
| 测试框架 | xUnit | .NET标准测试框架；简洁高效 |
| 异步 | Task.Run + async/await | 并行加载数据；避免UI卡顿 |

## 4. 系统架构设计

### 4.1 整体架构

```
┌─────────────────────────────────┐
│          表示层 (Forms)           │
│  LoginForm / StudentMainForm /   │
│  AdminMainForm / ...  (9 Forms)  │
├─────────────────────────────────┤
│         依赖注入容器              │
│        AppServices               │
├─────────────────────────────────┤
│      数据访问层 (DAL)             │
│  9 Interfaces + 9 DAO 实现       │
│  IDbHelper → DbHelper            │
├─────────────────────────────────┤
│      数据库层 (LocalDB)           │
│  SchoolDB (8 Tables)             │
└─────────────────────────────────┘
```

### 4.2 数据库表结构（8张表）

- Majors（专业）：Id, Name
- Classes（行政班级）：Id, Name, MajorId(FK)
- Students（学生）：Id, StudentNo(UNIQUE), Name, Password, ClassId(FK)
- Teachers（教师）：Id, TeacherNo(UNIQUE), Name, Password
- Courses（课程）：Id, Name, Type(Required/Elective)
- CourseInstances（开课实例）：Id, CourseId(FK), TeacherId(FK), Semester, TimeSlot, Location
- Enrollments（选课记录）：Id, StudentId(FK), CourseInstanceId(FK), EnrolledAt, UNIQUE(StudentId, CourseInstanceId)
- Admins（管理员）：Id, Username(UNIQUE), Password

### 4.3 项目结构

```
SchoolSystem/
├── Interfaces/          # 9个DAO接口 + IDbHelper接口
├── DAL/                 # 9个DAO实现 + DbHelper
├── Forms/               # 9个WinForm窗体
├── SchoolSystem.Tests/  # xUnit测试项目（15个测试用例）
├── AppServices.cs       # 依赖注入容器
├── PasswordHelper.cs    # SHA256密码哈希
├── DatabaseInitializer.cs  # 自动建库
├── Program.cs           # 应用入口
├── App.config           # 数据库连接配置
├── init-db.sql          # 数据库初始化脚本
├── Project_Proposal.md  # 本文件
├── Testing_Report.md    # 测试报告
└── AI_Prompt_Records.md # AI协同编程交互记录
```

## 5. 开发环境说明

| 工具 | 版本/说明 |
|------|----------|
| IDE | Visual Studio 2022 / VS Code |
| .NET SDK | .NET 9.0 |
| 数据库 | SQL Server LocalDB (MSSQLLocalDB) |
| 测试框架 | xUnit 2.9.2 |
| AI工具 | Claude Code |
| NuGet依赖 | Microsoft.Data.SqlClient 5.2.2, System.Configuration.ConfigurationManager 9.0.0 |

## 6. 项目Clone地址

https://github.com/yxd-xxl/WINDOW_WORK.git
