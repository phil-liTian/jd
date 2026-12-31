# Knife4j + DTO/VO 分层改造 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在现有项目中引入 Knife4j 文档、MapStruct 转换，并为所有业务 Controller 补齐 VO 响应层，使实体与视图彻底分离。

**Architecture:** 新增 `vo/` 包存放所有视图对象，新增 `mapstruct/` 包存放 MapStruct 转换接口；Controller 返回值从 Entity 改为 VO；DTO/VO 字段补 `@Schema` 注解，Controller 补 `@Tag`/`@Operation`/`@Parameter`，使 Knife4j UI 可直接调试。

**Tech Stack:** Spring Boot 3.2、Knife4j 4.4.0（含 springdoc-openapi3）、MapStruct 1.5.5.Final、Jakarta Validation

---

## 文件总览

### 新增文件

| 文件路径 | 职责 |
|---|---|
| `src/main/java/com/example/demo/config/Knife4jConfig.java` | OpenAPI 元信息 Bean |
| `src/main/java/com/example/demo/vo/UserVO.java` | User 视图响应对象 |
| `src/main/java/com/example/demo/vo/EmployeeVO.java` | Employee 视图响应对象 |
| `src/main/java/com/example/demo/vo/MpEmployeeVO.java` | MpEmployee 视图响应对象（含 statusLabel） |
| `src/main/java/com/example/demo/vo/ResumeVO.java` | Resume 嵌套视图对象 |
| `src/main/java/com/example/demo/vo/EmployeeProjectVO.java` | EmployeeProject 嵌套视图对象 |
| `src/main/java/com/example/demo/vo/EmployeeWithResumeVO.java` | 一对一查询响应 VO |
| `src/main/java/com/example/demo/vo/EmployeeWithProjectsVO.java` | 一对多查询响应 VO |
| `src/main/java/com/example/demo/vo/ProductVO.java` | Product 视图响应对象 |
| `src/main/java/com/example/demo/mapstruct/UserMapper.java` | User → UserVO 转换接口 |
| `src/main/java/com/example/demo/mapstruct/EmployeeMapper.java` | Employee/ResultMap → VO 转换接口 |
| `src/main/java/com/example/demo/mapstruct/ProductMapper.java` | Product → ProductVO 转换接口 |

### 修改文件

| 文件路径 | 改动内容 |
|---|---|
| `pom.xml` | 新增 Knife4j + MapStruct 依赖 |
| `src/main/java/com/example/demo/dto/UserDTO.java` | 字段加 `@Schema` |
| `src/main/java/com/example/demo/dto/EmployeeQuery.java` | 字段加 `@Schema` |
| `src/main/java/com/example/demo/dto/MpEmployeeQuery.java` | 字段加 `@Schema` |
| `src/main/java/com/example/demo/controller/UserController.java` | 加 Knife4j 注解、返回 UserVO |
| `src/main/java/com/example/demo/controller/EmployeeController.java` | 加 Knife4j 注解、返回 EmployeeVO |
| `src/main/java/com/example/demo/controller/MpEmployeeController.java` | 加 Knife4j 注解、返回 MpEmployeeVO |
| `src/main/java/com/example/demo/controller/ResultMapController.java` | 加 Knife4j 注解、返回 *WithResumeVO / *WithProjectsVO |
| `src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java` | 加 Knife4j 注解、返回 ProductVO |

---

## Task 1: 添加 Maven 依赖

**Files:**
- Modify: `pom.xml`

- [ ] **Step 1: 在 `pom.xml` 的 `<dependencies>` 块末尾追加 Knife4j 和 MapStruct 依赖**

找到 `</dependencies>` 关闭标签，在其之前插入：

```xml
        <dependency>
            <groupId>com.github.xiaoymin</groupId>
            <artifactId>knife4j-openapi3-jakarta-spring-boot-starter</artifactId>
            <version>4.4.0</version>
        </dependency>
        <dependency>
            <groupId>org.mapstruct</groupId>
            <artifactId>mapstruct</artifactId>
            <version>1.5.5.Final</version>
        </dependency>
        <dependency>
            <groupId>org.mapstruct</groupId>
            <artifactId>mapstruct-processor</artifactId>
            <version>1.5.5.Final</version>
            <scope>provided</scope>
        </dependency>
```

- [ ] **Step 2: 验证依赖下载成功**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS，无报错。

- [ ] **Step 3: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add pom.xml
rtk git commit -m "chore: add Knife4j 4.4.0 and MapStruct 1.5.5 dependencies"
```

---

## Task 2: 创建 Knife4jConfig

**Files:**
- Create: `src/main/java/com/example/demo/config/Knife4jConfig.java`

- [ ] **Step 1: 创建配置类**

```java
package com.example.demo.config;

import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Info;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class Knife4jConfig {

    @Bean
    public OpenAPI openAPI() {
        return new OpenAPI()
                .info(new Info()
                        .title("SpringBoot Demo API")
                        .version("1.0")
                        .description("Spring Boot 学习示例：User CRUD、MyBatis 动态 SQL、MyBatis-Plus、Redis、事务"));
    }
}
```

- [ ] **Step 2: 启动应用验证 Knife4j UI 可访问**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn spring-boot:run &
sleep 15 && curl -s -o /dev/null -w "%{http_code}" http://localhost:8080/doc.html
```

预期：返回 `200`（页面可访问）。验证后用 `kill %1` 停止。

- [ ] **Step 3: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/config/Knife4jConfig.java
rtk git commit -m "feat: add Knife4j OpenAPI configuration"
```

---

## Task 3: User 模块 VO + MapStruct + Knife4j 注解

**Files:**
- Create: `src/main/java/com/example/demo/vo/UserVO.java`
- Create: `src/main/java/com/example/demo/mapstruct/UserMapper.java`
- Modify: `src/main/java/com/example/demo/dto/UserDTO.java`
- Modify: `src/main/java/com/example/demo/controller/UserController.java`

- [ ] **Step 1: 创建 UserVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.time.LocalDateTime;

@Schema(description = "用户响应对象")
public class UserVO {

    @Schema(description = "用户 ID", example = "1")
    private Long id;

    @Schema(description = "用户名", example = "zhangsan")
    private String username;

    @Schema(description = "邮箱", example = "zhangsan@example.com")
    private String email;

    @Schema(description = "手机号", example = "13800138000")
    private String phone;

    @Schema(description = "年龄", example = "25")
    private Integer age;

    @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
    private LocalDateTime createdAt;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public Integer getAge() { return age; }
    public void setAge(Integer age) { this.age = age; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
}
```

- [ ] **Step 2: 创建 UserMapper（MapStruct 接口）**

```java
package com.example.demo.mapstruct;

import com.example.demo.entity.User;
import com.example.demo.vo.UserVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface UserMapper {
    UserVO toVO(User user);
    List<UserVO> toVOList(List<User> users);
}
```

- [ ] **Step 3: 给 UserDTO 字段补 @Schema 注解**

将 `src/main/java/com/example/demo/dto/UserDTO.java` 完整替换为：

```java
package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.*;

@Schema(description = "用户请求对象")
public class UserDTO {

    @Schema(description = "用户 ID（更新时必填）", example = "1")
    private Long id;

    @Schema(description = "用户名，2-20 个字符", example = "zhangsan")
    @NotBlank(message = "用户名不能为空")
    @Size(min = 2, max = 20, message = "用户名长度必须在 2-20 之间")
    private String username;

    @Schema(description = "邮箱地址", example = "zhangsan@example.com")
    @NotBlank(message = "邮箱不能为空")
    @Email(message = "邮箱格式不正确")
    private String email;

    @Schema(description = "手机号，11 位国内号码", example = "13800138000")
    @Pattern(regexp = "^1[3-9]\\d{9}$", message = "手机号格式不正确")
    private String phone;

    @Schema(description = "年龄，1-150", example = "25")
    @Min(value = 1, message = "年龄不能小于 1")
    @Max(value = 150, message = "年龄不能大于 150")
    private Integer age;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public Integer getAge() { return age; }
    public void setAge(Integer age) { this.age = age; }
}
```

- [ ] **Step 4: 更新 UserController（注入 UserMapper、改返回类型为 UserVO、加 Knife4j 注解）**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.UserDTO;
import com.example.demo.entity.User;
import com.example.demo.mapstruct.UserMapper;
import com.example.demo.service.UserService;
import com.example.demo.vo.UserVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "用户管理", description = "用户 CRUD 接口")
@RestController
@RequestMapping("/api/users")
public class UserController {

    @Autowired
    private UserService userService;

    @Autowired
    private UserMapper userMapper;

    @Operation(summary = "创建用户")
    @PostMapping
    public Result<UserVO> create(@Valid @RequestBody UserDTO dto) {
        return Result.success(userMapper.toVO(userService.create(toEntity(dto))));
    }

    @Operation(summary = "查询所有用户")
    @GetMapping("/list")
    public Result<List<UserVO>> list() {
        return Result.success(userMapper.toVOList(userService.findAll()));
    }

    @Operation(summary = "查询单个用户")
    @GetMapping("/detail")
    public Result<UserVO> detail(@Parameter(description = "用户 ID", example = "1") @RequestParam Long id) {
        return Result.success(userMapper.toVO(userService.findById(id)));
    }

    @Operation(summary = "更新用户")
    @PutMapping
    public Result<UserVO> update(@Valid @RequestBody UserDTO dto) {
        return Result.success(userMapper.toVO(userService.update(toEntity(dto))));
    }

    @Operation(summary = "删除用户")
    @DeleteMapping
    public Result<Void> delete(@Parameter(description = "用户 ID", example = "1") @RequestParam Long id) {
        userService.deleteById(id);
        return Result.success();
    }

    @Operation(summary = "批量创建用户")
    @PostMapping("/batch")
    public Result<List<UserVO>> batchCreate(@RequestBody List<UserDTO> dtos) {
        List<User> users = dtos.stream().map(this::toEntity).collect(java.util.stream.Collectors.toList());
        return Result.success(userMapper.toVOList(userService.batchCreate(users)));
    }

    private User toEntity(UserDTO dto) {
        User user = new User();
        user.setId(dto.getId());
        user.setUsername(dto.getUsername());
        user.setEmail(dto.getEmail());
        user.setPhone(dto.getPhone());
        user.setAge(dto.getAge());
        return user;
    }
}
```

- [ ] **Step 5: 编译验证**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 6: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/vo/UserVO.java \
  src/main/java/com/example/demo/mapstruct/UserMapper.java \
  src/main/java/com/example/demo/dto/UserDTO.java \
  src/main/java/com/example/demo/controller/UserController.java
rtk git commit -m "feat: User 模块 VO 分层 + MapStruct + Knife4j 注解"
```

---

## Task 4: Employee 模块 VO + MapStruct + Knife4j 注解

**Files:**
- Create: `src/main/java/com/example/demo/vo/EmployeeVO.java`
- Create: `src/main/java/com/example/demo/mapstruct/EmployeeMapper.java`
- Modify: `src/main/java/com/example/demo/dto/EmployeeQuery.java`
- Modify: `src/main/java/com/example/demo/controller/EmployeeController.java`

- [ ] **Step 1: 创建 EmployeeVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Schema(description = "员工响应对象")
public class EmployeeVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "张三")
    private String name;

    @Schema(description = "部门", example = "技术部")
    private String department;

    @Schema(description = "职位", example = "后端工程师")
    private String position;

    @Schema(description = "薪资", example = "15000.00")
    private BigDecimal salary;

    @Schema(description = "年龄", example = "28")
    private Integer age;

    @Schema(description = "状态：1=正常，0=离职", example = "1")
    private Integer status;

    @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
    private LocalDateTime createdAt;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public BigDecimal getSalary() { return salary; }
    public void setSalary(BigDecimal salary) { this.salary = salary; }
    public Integer getAge() { return age; }
    public void setAge(Integer age) { this.age = age; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
}
```

- [ ] **Step 2: 创建 EmployeeMapper（MapStruct 接口）**

```java
package com.example.demo.mapstruct;

import com.example.demo.entity.Employee;
import com.example.demo.vo.EmployeeVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface EmployeeMapper {
    EmployeeVO toVO(Employee employee);
    List<EmployeeVO> toVOList(List<Employee> employees);
}
```

- [ ] **Step 3: 给 EmployeeQuery 字段补 @Schema**

将 `src/main/java/com/example/demo/dto/EmployeeQuery.java` 完整替换为：

```java
package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;

@Schema(description = "员工查询条件")
public class EmployeeQuery {

    @Schema(description = "姓名（模糊匹配）", example = "张")
    private String name;

    @Schema(description = "部门", example = "技术部")
    private String department;

    @Schema(description = "职位", example = "工程师")
    private String position;

    @Schema(description = "状态：1=正常，0=离职", example = "1")
    private Integer status;

    @Schema(description = "最低薪资", example = "10000")
    private BigDecimal minSalary;

    @Schema(description = "最高薪资", example = "30000")
    private BigDecimal maxSalary;

    @Schema(description = "最小年龄", example = "20")
    private Integer minAge;

    @Schema(description = "最大年龄", example = "40")
    private Integer maxAge;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public BigDecimal getMinSalary() { return minSalary; }
    public void setMinSalary(BigDecimal minSalary) { this.minSalary = minSalary; }
    public BigDecimal getMaxSalary() { return maxSalary; }
    public void setMaxSalary(BigDecimal maxSalary) { this.maxSalary = maxSalary; }
    public Integer getMinAge() { return minAge; }
    public void setMinAge(Integer minAge) { this.minAge = minAge; }
    public Integer getMaxAge() { return maxAge; }
    public void setMaxAge(Integer maxAge) { this.maxAge = maxAge; }
}
```

- [ ] **Step 4: 更新 EmployeeController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import com.example.demo.mapstruct.EmployeeMapper;
import com.example.demo.service.EmployeeService;
import com.example.demo.vo.EmployeeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "员工管理（MyBatis 动态 SQL）", description = "演示 where/if/foreach/set/trim 动态 SQL")
@RestController
@RequestMapping("/api/employee")
public class EmployeeController {

    @Autowired
    private EmployeeService employeeService;

    @Autowired
    private EmployeeMapper employeeMapper;

    @Operation(summary = "多条件搜索员工（<where> + <if>）")
    @GetMapping("/search")
    public Result<List<EmployeeVO>> search(EmployeeQuery query) {
        return Result.success(employeeMapper.toVOList(employeeService.search(query)));
    }

    @Operation(summary = "批量按 ID 查询（<foreach> IN）")
    @GetMapping("/batch")
    public Result<List<EmployeeVO>> findByIds(
            @Parameter(description = "员工 ID 列表，逗号分隔", example = "1,2,3") @RequestParam List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Result.error(400, "ids 不能为空");
        }
        return Result.success(employeeMapper.toVOList(employeeService.findByIds(ids)));
    }

    @Operation(summary = "批量插入员工（<foreach> VALUES）")
    @PostMapping("/batch")
    public Result<Integer> batchInsert(@RequestBody List<Employee> employees) {
        if (employees == null || employees.isEmpty()) {
            return Result.error(400, "员工列表不能为空");
        }
        return Result.success(employeeService.batchInsert(employees));
    }

    @Operation(summary = "按需更新字段（<set> + <if>）")
    @PutMapping("/{id}")
    public Result<Integer> updateSelective(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id,
            @RequestBody Employee employee) {
        employee.setId(id);
        return Result.success(employeeService.updateSelective(employee));
    }

    @Operation(summary = "批量删除（<foreach> IN）")
    @DeleteMapping("/batch")
    public Result<Integer> deleteByIds(
            @Parameter(description = "员工 ID 列表，逗号分隔", example = "1,2,3") @RequestParam List<Long> ids) {
        if (ids == null || ids.isEmpty()) {
            return Result.error(400, "ids 不能为空");
        }
        return Result.success(employeeService.deleteByIds(ids));
    }

    @Operation(summary = "统计员工数量（<trim>）")
    @GetMapping("/count")
    public Result<Long> count(EmployeeQuery query) {
        return Result.success(employeeService.countByCondition(query));
    }
}
```

- [ ] **Step 5: 编译验证**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 6: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/vo/EmployeeVO.java \
  src/main/java/com/example/demo/mapstruct/EmployeeMapper.java \
  src/main/java/com/example/demo/dto/EmployeeQuery.java \
  src/main/java/com/example/demo/controller/EmployeeController.java
rtk git commit -m "feat: Employee 模块 VO 分层 + MapStruct + Knife4j 注解"
```

---

## Task 5: MpEmployee 模块 VO + MapStruct（自定义转换）+ Knife4j 注解

**Files:**
- Create: `src/main/java/com/example/demo/vo/MpEmployeeVO.java`
- Create: `src/main/java/com/example/demo/mapstruct/MpEmployeeMapper.java`
- Modify: `src/main/java/com/example/demo/dto/MpEmployeeQuery.java`
- Modify: `src/main/java/com/example/demo/controller/MpEmployeeController.java`

- [ ] **Step 1: 创建 MpEmployeeVO（含 statusLabel，不暴露原始 status 整数）**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Schema(description = "MyBatis-Plus 员工响应对象")
public class MpEmployeeVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "李四")
    private String name;

    @Schema(description = "部门", example = "产品部")
    private String department;

    @Schema(description = "职位", example = "产品经理")
    private String position;

    @Schema(description = "薪资", example = "18000.00")
    private BigDecimal salary;

    @Schema(description = "年龄", example = "30")
    private Integer age;

    @Schema(description = "状态描述", example = "正常")
    private String statusLabel;

    @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
    private LocalDateTime createdAt;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public BigDecimal getSalary() { return salary; }
    public void setSalary(BigDecimal salary) { this.salary = salary; }
    public Integer getAge() { return age; }
    public void setAge(Integer age) { this.age = age; }
    public String getStatusLabel() { return statusLabel; }
    public void setStatusLabel(String statusLabel) { this.statusLabel = statusLabel; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
}
```

- [ ] **Step 2: 创建 MpEmployeeMapper（演示 MapStruct 自定义字段映射）**

注意：`status` 字段有 `@TableLogic(value = "1", delval = "0")`，1 = 正常，0 = 已删除。

```java
package com.example.demo.mapstruct;

import com.example.demo.entity.MpEmployee;
import com.example.demo.vo.MpEmployeeVO;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

@Mapper(componentModel = "spring")
public interface MpEmployeeMapper {

    @Mapping(target = "statusLabel",
             expression = "java(e.getStatus() != null && e.getStatus() == 1 ? \"正常\" : \"已删除\")")
    MpEmployeeVO toVO(MpEmployee e);
}
```

- [ ] **Step 3: 给 MpEmployeeQuery 字段补 @Schema**

将 `src/main/java/com/example/demo/dto/MpEmployeeQuery.java` 完整替换为：

```java
package com.example.demo.dto;

import io.swagger.v3.oas.annotations.media.Schema;
import java.math.BigDecimal;

@Schema(description = "MP 员工分页查询条件")
public class MpEmployeeQuery {

    @Schema(description = "页码，从 1 开始", example = "1")
    private int page = 1;

    @Schema(description = "每页条数", example = "5")
    private int size = 5;

    @Schema(description = "姓名（模糊匹配）", example = "李")
    private String name;

    @Schema(description = "部门", example = "产品部")
    private String department;

    @Schema(description = "最低薪资", example = "10000")
    private BigDecimal minSalary;

    @Schema(description = "最高薪资", example = "30000")
    private BigDecimal maxSalary;

    public int getPage() { return page; }
    public void setPage(int page) { this.page = page; }
    public int getSize() { return size; }
    public void setSize(int size) { this.size = size; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public BigDecimal getMinSalary() { return minSalary; }
    public void setMinSalary(BigDecimal minSalary) { this.minSalary = minSalary; }
    public BigDecimal getMaxSalary() { return maxSalary; }
    public void setMaxSalary(BigDecimal maxSalary) { this.maxSalary = maxSalary; }
}
```

- [ ] **Step 4: 更新 MpEmployeeController**

`IPage<MpEmployee>` 通过 `IPage.convert()` 转换为 `IPage<MpEmployeeVO>`，无需额外包装类。

```java
package com.example.demo.controller;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.example.demo.common.Result;
import com.example.demo.dto.MpEmployeeQuery;
import com.example.demo.entity.MpEmployee;
import com.example.demo.mapstruct.MpEmployeeMapper;
import com.example.demo.service.MpEmployeeService;
import com.example.demo.vo.MpEmployeeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@Tag(name = "员工管理（MyBatis-Plus）", description = "演示 LambdaQueryWrapper、分页插件、@TableLogic 逻辑删除")
@RestController
@RequestMapping("/api/mp-employee")
public class MpEmployeeController {

    @Autowired
    private MpEmployeeService mpEmployeeService;

    @Autowired
    private MpEmployeeMapper mpEmployeeMapper;

    @Operation(summary = "分页查询员工（LambdaQueryWrapper + 分页插件，@TableLogic 自动过滤已删除）")
    @GetMapping("/page")
    public Result<IPage<MpEmployeeVO>> page(MpEmployeeQuery query) {
        IPage<MpEmployee> page = mpEmployeeService.page(query);
        IPage<MpEmployeeVO> voPage = page.convert(mpEmployeeMapper::toVO);
        return Result.success(voPage);
    }

    @Operation(summary = "逻辑删除员工（@TableLogic：UPDATE status=0）")
    @DeleteMapping("/{id}")
    public Result<Integer> logicDelete(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(mpEmployeeService.logicDelete(id));
    }

    @Operation(summary = "新增员工")
    @PostMapping
    public Result<Integer> insert(@RequestBody MpEmployee employee) {
        return Result.success(mpEmployeeService.insert(employee));
    }
}
```

- [ ] **Step 5: 编译验证**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 6: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/vo/MpEmployeeVO.java \
  src/main/java/com/example/demo/mapstruct/MpEmployeeMapper.java \
  src/main/java/com/example/demo/dto/MpEmployeeQuery.java \
  src/main/java/com/example/demo/controller/MpEmployeeController.java
rtk git commit -m "feat: MpEmployee 模块 VO 分层 + MapStruct 自定义转换 + Knife4j 注解"
```

---

## Task 6: ResultMap 模块 VO + MapStruct + Knife4j 注解

**Files:**
- Create: `src/main/java/com/example/demo/vo/ResumeVO.java`
- Create: `src/main/java/com/example/demo/vo/EmployeeProjectVO.java`
- Create: `src/main/java/com/example/demo/vo/EmployeeWithResumeVO.java`
- Create: `src/main/java/com/example/demo/vo/EmployeeWithProjectsVO.java`
- Create: `src/main/java/com/example/demo/mapstruct/ResultMapMapper.java`
- Modify: `src/main/java/com/example/demo/controller/ResultMapController.java`

- [ ] **Step 1: 创建 ResumeVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.time.LocalDateTime;

@Schema(description = "简历信息")
public class ResumeVO {

    @Schema(description = "简历 ID", example = "1")
    private Long id;

    @Schema(description = "学历", example = "本科")
    private String education;

    @Schema(description = "毕业院校", example = "清华大学")
    private String school;

    @Schema(description = "个人简介", example = "5 年 Java 开发经验")
    private String summary;

    @Schema(description = "创建时间", example = "2024-01-01T10:00:00")
    private LocalDateTime createdAt;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getEducation() { return education; }
    public void setEducation(String education) { this.education = education; }
    public String getSchool() { return school; }
    public void setSchool(String school) { this.school = school; }
    public String getSummary() { return summary; }
    public void setSummary(String summary) { this.summary = summary; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }
}
```

- [ ] **Step 2: 创建 EmployeeProjectVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "项目经历")
public class EmployeeProjectVO {

    @Schema(description = "项目 ID", example = "1")
    private Long id;

    @Schema(description = "项目名称", example = "电商平台改版")
    private String name;

    @Schema(description = "担任角色", example = "后端负责人")
    private String role;

    @Schema(description = "开始年份", example = "2022")
    private Integer startYear;

    @Schema(description = "结束年份", example = "2023")
    private Integer endYear;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getRole() { return role; }
    public void setRole(String role) { this.role = role; }
    public Integer getStartYear() { return startYear; }
    public void setStartYear(Integer startYear) { this.startYear = startYear; }
    public Integer getEndYear() { return endYear; }
    public void setEndYear(Integer endYear) { this.endYear = endYear; }
}
```

- [ ] **Step 3: 创建 EmployeeWithResumeVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "员工 + 简历（一对一）")
public class EmployeeWithResumeVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "张三")
    private String name;

    @Schema(description = "部门", example = "技术部")
    private String department;

    @Schema(description = "职位", example = "后端工程师")
    private String position;

    @Schema(description = "简历信息")
    private ResumeVO resume;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public ResumeVO getResume() { return resume; }
    public void setResume(ResumeVO resume) { this.resume = resume; }
}
```

- [ ] **Step 4: 创建 EmployeeWithProjectsVO**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;
import java.util.List;

@Schema(description = "员工 + 项目列表（一对多）")
public class EmployeeWithProjectsVO {

    @Schema(description = "员工 ID", example = "1")
    private Long id;

    @Schema(description = "姓名", example = "李四")
    private String name;

    @Schema(description = "部门", example = "产品部")
    private String department;

    @Schema(description = "职位", example = "产品经理")
    private String position;

    @Schema(description = "项目列表")
    private List<EmployeeProjectVO> projects;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDepartment() { return department; }
    public void setDepartment(String department) { this.department = department; }
    public String getPosition() { return position; }
    public void setPosition(String position) { this.position = position; }
    public List<EmployeeProjectVO> getProjects() { return projects; }
    public void setProjects(List<EmployeeProjectVO> projects) { this.projects = projects; }
}
```

- [ ] **Step 5: 创建 ResultMapMapper（MapStruct 接口，嵌套对象自动映射）**

MapStruct 遇到嵌套对象（`Resume` → `ResumeVO`，`EmployeeProject` → `EmployeeProjectVO`）时，只要同名字段类型兼容，会自动递归转换。

```java
package com.example.demo.mapstruct;

import com.example.demo.entity.EmployeeWithProjects;
import com.example.demo.entity.EmployeeWithResume;
import com.example.demo.vo.EmployeeWithProjectsVO;
import com.example.demo.vo.EmployeeWithResumeVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface ResultMapMapper {
    EmployeeWithResumeVO toResumeVO(EmployeeWithResume e);
    List<EmployeeWithResumeVO> toResumeVOList(List<EmployeeWithResume> list);

    EmployeeWithProjectsVO toProjectsVO(EmployeeWithProjects e);
    List<EmployeeWithProjectsVO> toProjectsVOList(List<EmployeeWithProjects> list);
}
```

- [ ] **Step 6: 更新 ResultMapController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.mapstruct.ResultMapMapper;
import com.example.demo.service.ResultMapService;
import com.example.demo.vo.EmployeeWithProjectsVO;
import com.example.demo.vo.EmployeeWithResumeVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@Tag(name = "ResultMap 演示", description = "演示 MyBatis <association> 一对一 和 <collection> 一对多")
@RestController
@RequestMapping("/api/result-map")
public class ResultMapController {

    @Autowired
    private ResultMapService resultMapService;

    @Autowired
    private ResultMapMapper resultMapMapper;

    @Operation(summary = "查询所有员工及其简历（<association> 一对一）")
    @GetMapping("/with-resume")
    public Result<List<EmployeeWithResumeVO>> findAllWithResume() {
        return Result.success(resultMapMapper.toResumeVOList(resultMapService.findAllWithResume()));
    }

    @Operation(summary = "查询单个员工及其简历")
    @GetMapping("/with-resume/{id}")
    public Result<EmployeeWithResumeVO> findWithResumeById(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(resultMapMapper.toResumeVO(resultMapService.findWithResumeById(id)));
    }

    @Operation(summary = "查询所有员工及其项目列表（<collection> 一对多）")
    @GetMapping("/with-projects")
    public Result<List<EmployeeWithProjectsVO>> findAllWithProjects() {
        return Result.success(resultMapMapper.toProjectsVOList(resultMapService.findAllWithProjects()));
    }

    @Operation(summary = "查询单个员工及其项目列表")
    @GetMapping("/with-projects/{id}")
    public Result<EmployeeWithProjectsVO> findWithProjectsById(
            @Parameter(description = "员工 ID", example = "1") @PathVariable Long id) {
        return Result.success(resultMapMapper.toProjectsVO(resultMapService.findWithProjectsById(id)));
    }
}
```

- [ ] **Step 7: 编译验证**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 8: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/vo/ResumeVO.java \
  src/main/java/com/example/demo/vo/EmployeeProjectVO.java \
  src/main/java/com/example/demo/vo/EmployeeWithResumeVO.java \
  src/main/java/com/example/demo/vo/EmployeeWithProjectsVO.java \
  src/main/java/com/example/demo/mapstruct/ResultMapMapper.java \
  src/main/java/com/example/demo/controller/ResultMapController.java
rtk git commit -m "feat: ResultMap 模块 VO 分层 + MapStruct 嵌套映射 + Knife4j 注解"
```

---

## Task 7: Product 模块 VO + MapStruct + Knife4j 注解

**Files:**
- Create: `src/main/java/com/example/demo/vo/ProductVO.java`
- Create: `src/main/java/com/example/demo/mapstruct/ProductMapper.java`
- Modify: `src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java`

- [ ] **Step 1: 创建 ProductVO（不暴露 version 乐观锁版本号）**

```java
package com.example.demo.vo;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "商品响应对象")
public class ProductVO {

    @Schema(description = "商品 ID", example = "1")
    private Long id;

    @Schema(description = "商品名称", example = "测试商品A")
    private String name;

    @Schema(description = "库存数量", example = "100")
    private Integer stock;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStock() { return stock; }
    public void setStock(Integer stock) { this.stock = stock; }
}
```

- [ ] **Step 2: 创建 ProductMapper（MapStruct 接口）**

```java
package com.example.demo.mapstruct;

import com.example.demo.entity.Product;
import com.example.demo.vo.ProductVO;
import org.mapstruct.Mapper;

@Mapper(componentModel = "spring")
public interface ProductMapper {
    ProductVO toVO(Product product);
}
```

- [ ] **Step 3: 更新 CacheConsistencyDemoController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.mapstruct.ProductMapper;
import com.example.demo.service.CacheConsistencyDemoService;
import com.example.demo.vo.ProductVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@Tag(name = "Redis 缓存一致性演示", description = "对比先写缓存 vs 先写 DB 的一致性差异")
@RestController
@RequestMapping("/api/cache-consistency")
public class CacheConsistencyDemoController {

    @Autowired
    private CacheConsistencyDemoService cacheConsistencyDemoService;

    @Autowired
    private ProductMapper productMapper;

    @Operation(summary = "读取商品（Cache-Aside）")
    @GetMapping("/product")
    public Result<ProductVO> getProduct(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.getProduct(id)));
    }

    @Operation(summary = "【Bad】先写缓存再写 DB：failDb=true 时缓存被污染")
    @PutMapping("/bad")
    public Result<ProductVO> updateBad(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id,
            @Parameter(description = "新库存", example = "999") @RequestParam Integer stock,
            @Parameter(description = "是否模拟 DB 失败", example = "false") @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.updateBad(id, stock, failDb)));
    }

    @Operation(summary = "【Good】先写 DB 再删缓存：failDb=true 时缓存不受影响")
    @PutMapping("/good")
    public Result<ProductVO> updateGood(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id,
            @Parameter(description = "新库存", example = "999") @RequestParam Integer stock,
            @Parameter(description = "是否模拟 DB 失败", example = "false") @RequestParam(defaultValue = "false") boolean failDb) {
        return Result.success(productMapper.toVO(cacheConsistencyDemoService.updateGood(id, stock, failDb)));
    }

    @Operation(summary = "手动清除缓存，重置演示状态")
    @DeleteMapping("/cache")
    public Result<String> evict(
            @Parameter(description = "商品 ID", example = "1") @RequestParam Long id) {
        cacheConsistencyDemoService.evict(id);
        return Result.success("缓存已清除: demo:cs:" + id);
    }
}
```

- [ ] **Step 4: 编译验证**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn compile -q
```

预期：BUILD SUCCESS。

- [ ] **Step 5: 运行现有测试，确认无回归**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn test -q 2>&1 | tail -20
```

预期：Tests run 中无 FAILURES/ERRORS（部分需要数据库的集成测试可能跳过，属正常）。

- [ ] **Step 6: 提交**

```bash
cd /Users/litian.phil/phil/java/springboot-demo
rtk git add src/main/java/com/example/demo/vo/ProductVO.java \
  src/main/java/com/example/demo/mapstruct/ProductMapper.java \
  src/main/java/com/example/demo/controller/CacheConsistencyDemoController.java
rtk git commit -m "feat: Product 模块 VO 分层 + MapStruct + Knife4j 注解"
```

---

## Task 8: 端到端验证（Knife4j UI）

- [ ] **Step 1: 启动应用**

```bash
cd /Users/litian.phil/phil/java/springboot-demo && mvn spring-boot:run
```

- [ ] **Step 2: 打开 Knife4j UI 验证**

访问 `http://localhost:8080/doc.html`，确认：

1. 左侧出现以下分组：用户管理 / 员工管理（MyBatis 动态 SQL）/ 员工管理（MyBatis-Plus）/ ResultMap 演示 / Redis 缓存一致性演示
2. 任选一个接口，点击"调试"，填入 example 中的示例值，能成功发送请求并收到响应
3. 响应 JSON 中**没有** `updatedAt` 字段（UserVO 不含该字段）
4. `GET /api/mp-employee/page` 响应中员工的 `statusLabel` 为 `"正常"` 而非整数 `1`

- [ ] **Step 3: 停止应用**

按 `Ctrl+C` 停止 `mvn spring-boot:run`。
