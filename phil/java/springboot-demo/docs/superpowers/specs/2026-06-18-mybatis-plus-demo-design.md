# MyBatis-Plus 分页 + 逻辑删除示例设计

## 目标

在现有 MyBatis 员工模块旁新增一套独立的 MyBatis-Plus 实现，两套代码并存，方便对比学习。覆盖三个核心特性：`LambdaQueryWrapper` 条件构造、分页插件、`@TableLogic` 逻辑删除。

## 策略

- 原有 `Employee` / `EmployeeMapper` / `EmployeeController` 等文件**完全不改动**
- 新模块以 `Mp` 前缀命名，操作同一张 `employee` 表
- 接口挂在 `/api/mp-employee` 路径下

## 依赖变更

`pom.xml` 新增 MyBatis-Plus starter（替换原有 `mybatis-spring-boot-starter`，两者不能共存）：

```xml
<dependency>
    <groupId>com.baomidou</groupId>
    <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
    <version>3.5.7</version>
</dependency>
```

> 注意：MyBatis-Plus 内置了 MyBatis，引入后需移除原来的 `mybatis-spring-boot-starter`。

## 新增文件

| 文件 | 说明 |
|------|------|
| `config/MybatisPlusConfig.java` | 注册分页插件 `MybatisPlusInterceptor` |
| `entity/MpEmployee.java` | `@TableName`、`@TableId`、`@TableLogic` |
| `mapper/MpEmployeeMapper.java` | 继承 `BaseMapper<MpEmployee>` |
| `dto/MpEmployeeQuery.java` | 分页+条件参数：page, size, name, department, minSalary, maxSalary |
| `service/MpEmployeeService.java` | 接口，声明三个方法 |
| `service/impl/MpEmployeeServiceImpl.java` | `LambdaQueryWrapper` + `selectPage` 实现 |
| `controller/MpEmployeeController.java` | 3 个 REST 接口 |

## 数据模型

`MpEmployee` 映射 `employee` 表，关键注解：

```java
@TableName("employee")
public class MpEmployee {
    @TableId(type = IdType.AUTO)
    private Long id;

    @TableLogic(value = "1", delval = "0")
    private Integer status;   // 1=正常，0=逻辑删除

    // name, department, position, salary, age, createdAt, updatedAt
}
```

`@TableLogic` 效果：
- 查询自动追加 `AND status = 1`
- `deleteById` 执行 `UPDATE employee SET status = 0 WHERE id = ?`

## 接口设计

### GET `/api/mp-employee/page` — 分页条件查询

请求参数：

| 参数 | 类型 | 说明 |
|------|------|------|
| page | int | 页码，默认 1 |
| size | int | 每页条数，默认 5 |
| name | String | 姓名模糊搜索（可选） |
| department | String | 部门精确匹配（可选） |
| minSalary | BigDecimal | 薪资下限（可选） |
| maxSalary | BigDecimal | 薪资上限（可选） |

返回：`Result<IPage<MpEmployee>>`，包含 records、total、pages、current 等分页元数据。

### DELETE `/api/mp-employee/{id}` — 逻辑删除

执行 `UPDATE employee SET status = 0 WHERE id = ?`，不物理删除。返回 `Result<Integer>`（影响行数）。

### POST `/api/mp-employee` — 新增员工

用于验证：新增后可查到；逻辑删除后查不到。返回 `Result<Integer>`。

## 核心 Service 实现

```java
LambdaQueryWrapper<MpEmployee> wrapper = new LambdaQueryWrapper<MpEmployee>()
    .like(StringUtils.hasText(query.getName()), MpEmployee::getName, query.getName())
    .eq(StringUtils.hasText(query.getDepartment()), MpEmployee::getDepartment, query.getDepartment())
    .ge(query.getMinSalary() != null, MpEmployee::getSalary, query.getMinSalary())
    .le(query.getMaxSalary() != null, MpEmployee::getSalary, query.getMaxSalary());

IPage<MpEmployee> result = mapper.selectPage(new Page<>(query.getPage(), query.getSize()), wrapper);
```

`status = 1` 的过滤由 `@TableLogic` 自动注入，不需要手写。

## 不在范围内

- 不修改 `init.sql`（`employee` 表已存在，`status` 字段语义兼容）
- 不添加测试（保持与其他 demo 模块一致）
- 不引入 MyBatis-Plus 的 `IService` / `ServiceImpl` 封装层
