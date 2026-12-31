# MyBatis 动态 SQL 示例模块设计

**日期**：2026-06-17  
**范围**：新增 Employee 演示模块，覆盖 `<if>`、`<foreach>`、`<where>`、`<set>`、`<trim>` 标签

---

## 目标

通过一个独立的 `Employee` 模块，系统演示 MyBatis XML Mapper 的完整动态 SQL 工具箱，不污染现有代码。

---

## 数据表

```sql
CREATE TABLE employee (
    id         BIGINT PRIMARY KEY AUTO_INCREMENT,
    name       VARCHAR(50)    NOT NULL,
    department VARCHAR(50),
    position   VARCHAR(50),
    salary     DECIMAL(10,2),
    age        INT,
    status     TINYINT        DEFAULT 1 COMMENT '1=在职 0=离职',
    created_at DATETIME       DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME       DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

字段刻意覆盖字符串、数值、范围、枚举多种类型，方便演示各种动态条件。

---

## 实体与 DTO

**`Employee`**（数据库实体）：`id`、`name`、`department`、`position`、`salary`、`age`、`status`、`createdAt`、`updatedAt`

**`EmployeeQuery`**（查询 DTO，所有字段均可选）：`name`（模糊）、`department`、`position`、`status`、`minSalary`、`maxSalary`、`minAge`、`maxAge`

---

## Mapper XML 方法

文件：`src/main/resources/mapper/EmployeeMapper.xml`

| 方法 | 演示标签 | 说明 |
|------|----------|------|
| `search(EmployeeQuery)` | `<where>` + `<if>` | 多条件可选搜索，任意字段组合过滤 |
| `findByIds(List<Long>)` | `<foreach>` IN | 批量按 ID 查询 |
| `batchInsert(List<Employee>)` | `<foreach>` VALUES | 批量插入 |
| `updateSelective(Employee)` | `<set>` + `<if>` | 只更新非 null 字段，忽略 null |
| `deleteByIds(List<Long>)` | `<foreach>` IN | 批量删除 |
| `countByCondition(EmployeeQuery)` | `<trim>` + `<if>` | 用 `<trim>` 替代 `<where>` 的等价写法 |

### 标签说明

- **`<where>`**：自动处理首个条件前的 `AND`/`OR`，条件全空时省略整个 WHERE 子句
- **`<if test="...">`**：条件成立才拼入对应 SQL 片段
- **`<foreach>`**：遍历集合，`collection`/`item`/`separator`/`open`/`close` 控制格式
- **`<set>`**：用于 UPDATE，自动去除末尾多余逗号
- **`<trim>`**：通用前缀/后缀处理，`<where>` 和 `<set>` 是其语法糖

---

## 分层结构

```
mapper/EmployeeMapper.java          (接口，无注解 SQL)
resources/mapper/EmployeeMapper.xml (所有 SQL 在此)
entity/Employee.java
dto/EmployeeQuery.java
service/EmployeeService.java
service/impl/EmployeeServiceImpl.java
controller/EmployeeController.java
sql/employee.sql                    (建表语句)
```

---

## HTTP 接口

基础路径：`/employee`

| 方法 | 路径 | 参数 | 调用 Mapper |
|------|------|------|-------------|
| GET | `/search` | query params（可选条件） | `search` |
| GET | `/batch` | `?ids=1,2,3` | `findByIds` |
| POST | `/batch` | body: `List<Employee>` | `batchInsert` |
| PUT | `/{id}` | body: `Employee` | `updateSelective` |
| DELETE | `/batch` | `?ids=1,2,3` | `deleteByIds` |
| GET | `/count` | query params（同 search） | `countByCondition` |

所有响应用现有 `Result<T>` 包装。

---

## 测试策略

与现有模块一致，不强制要求测试文件（焦点在 Mapper 演示），但如有集成测试可使用 `@SpringBootTest` 连接真实数据库验证动态 SQL 拼接结果。
