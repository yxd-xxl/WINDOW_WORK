# 学生选课系统 — 测试报告

## 1. 测试环境

| 项目 | 说明 |
|------|------|
| 测试框架 | xUnit 2.9.2 |
| 测试运行器 | xunit.runner.visualstudio 2.8.2 |
| 目标运行时 | .NET 9.0 |
| 测试数据库 | SchoolDB_Test (SQL Server LocalDB) |
| 测试类型 | 集成测试（直连真实LocalDB） |

## 2. TDD实践说明

本项目采用TDD（测试驱动开发）模式，开发流程遵循Red-Green-Refactor循环：

1. **Red阶段**：先编写失败的测试用例，定义期望的行为
2. **Green阶段**：编写最小化的生产代码使测试通过
3. **Refactor阶段**：重构代码优化结构，确保测试仍然通过

在DAL层重构过程中，先将所有DAO从static类改为接口+实例类，使代码可被Mock和测试，然后基于接口编写集成测试，验证数据库操作的SQL正确性和业务约束的有效性。

## 3. 测试用例与结果

### 3.1 PasswordHelperTests（5个单元测试）

| 编号 | 测试方法 | 测试内容 | 结果 |
|------|---------|---------|------|
| PH01 | Hash_ReturnsConsistentValue | 同一明文两次Hash结果一致 | ✅ PASS |
| PH02 | Hash_DifferentInputs_ReturnDifferent | 不同明文Hash结果不同 | ✅ PASS |
| PH03 | Verify_CorrectPassword_ReturnsTrue | 正确密码验证通过 | ✅ PASS |
| PH04 | Verify_WrongPassword_ReturnsFalse | 错误密码验证拒绝 | ✅ PASS |
| PH05 | Hash_EmptyString_DoesNotThrow | 空字符串不抛异常 | ✅ PASS |

### 3.2 StudentDaoTests（5个集成测试）

| 编号 | 测试方法 | 测试内容 | 结果 |
|------|---------|---------|------|
| SD01 | Insert_And_GetByStudentNo | 插入学生后通过学号查询成功 | ✅ PASS |
| SD02 | Login_WithCorrectPassword_ReturnsTrue | 正确密码登录成功 | ✅ PASS |
| SD03 | Login_WithWrongPassword_ReturnsFalse | 错误密码登录失败 | ✅ PASS |
| SD04 | Update_ChangesStudentInfo | 更新学生姓名/密码/班级全部生效 | ✅ PASS |
| SD05 | Delete_RemovesStudent | 删除后查询返回null | ✅ PASS |

### 3.3 EnrollmentDaoTests（5个集成测试）

| 编号 | 测试方法 | 测试内容 | 结果 |
|------|---------|---------|------|
| ED01 | Enroll_StudentWithinLimits_Succeeds | 正常选课成功写入数据库 | ✅ PASS |
| ED02 | Enroll_DuplicateEnrollment_Throws | UNIQUE约束阻止重复选课 | ✅ PASS |
| ED03 | CountByStudentId_ReturnsCorrectCount | 选课计数与实际一致 | ✅ PASS |
| ED04 | CountByStudentIdAndType_FiltersByType | 必修和选修分别正确计数 | ✅ PASS |
| ED05 | Delete_RemovesEnrollment | 退课后计数归零 | ✅ PASS |

## 4. 测试结果汇总

| 统计项 | 数值 |
|--------|------|
| 总测试用例数 | 15 |
| 通过 | 15 |
| 失败 | 0 |
| 跳过 | 0 |
| 执行时间 | ~2秒 |
| 通过率 | 100% |

## 5. 测试覆盖分析

- **单元测试覆盖**：PasswordHelper（纯逻辑类）完全通过单元测试覆盖，无外部依赖
- **集成测试覆盖**：StudentDao和EnrollmentDao通过集成测试验证了与真实LocalDB的SQL交互
- **业务规则验证**：选课约束（上限、重复选课）、密码安全（哈希存储和验证）均通过测试验证
- **未覆盖部分**：UI层（WinForm窗体）未纳入自动化测试——GUI自动化测试在课程项目中性价比不高，改为手动交互测试

## 6. 测试运行方式

```bash
cd SchoolSystem
dotnet test SchoolSystem.Tests/SchoolSystem.Tests.csproj
```

（此处插入dotnet test运行结果截图，显示15 passed, 0 failed, 0 skipped）
