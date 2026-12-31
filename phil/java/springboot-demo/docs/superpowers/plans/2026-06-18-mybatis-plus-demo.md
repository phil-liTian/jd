# MyBatis-Plus 分页 + 逻辑删除示例实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在现有 MyBatis 员工模块旁新增一套 MyBatis-Plus 实现，展示分页插件、LambdaQueryWrapper 条件构造、@TableLogic 逻辑删除三个核心特性，两套代码并存方便对比。

**Architecture:** 原有 Employee 相关文件完全不改动。新建 `MpEmployee` 实体（@TableLogic 标注 status 字段）、`MpEmployeeMapper` 继承 `BaseMapper`、`MpEmployeeService` + `MpEmployeeServiceImpl` 用 `LambdaQueryWrapper` + `selectPage` 实现分页条件查询，`MpEmployeeController` 挂在 `/api/mp-employee`。

**Tech Stack:** Spring Boot 3.2、MyBatis-Plus 3.5.7（替换 mybatis-spring-boot-starter）、MySQL

---

## 文件变更清单

| 操作 | 文件 | 说明 |
|------|------|------|
| 修改 | `pom.xml` | 替换 mybatis-spring-boot-starter → mybatis-plus-spring-boot3-starter |
| 修改 | `src/main/resources/application.yml` | mybatis: → mybatis-plus: |
| 新建 | `src/main/java/com/example/demo/config/MybatisPlusConfig.java` | 注册分页插件 |
| 新建 | `src/main/java/com/example/demo/entity/MpEmployee.java` | @TableLogic 实体 |
| 新建 | `src/main/java/com/example/demo/mapper/MpEmployeeMapper.java` | 继承 BaseMapper |
| 新建 | `src/main/java/com/example/demo/dto/MpEmployeeQuery.java` | 分页+条件参数 |
| 新建 | `src/main/java/com/example/demo/service/MpEmployeeService.java` | 接口 |
| 新建 | `src/main/java/com/example/demo/service/impl/MpEmployeeServiceImpl.java` | 实现 |
| 新建 | `src/main/java/com/example/demo/controller/MpEmployeeController.java` | 3 个接口 |

---

### Task 1: 替换依赖

**Files:**
- Modify: `pom.xml`

- [ ] **步骤 1：替换 pom.xml 中的 MyBatis 依赖**

  找到并替换以下内容：

  删除：
  ```xml
  <dependency>
      <groupId>org.mybatis.spring.boot</groupId>
      <artifactId>mybatis-spring-boot-starter</artifactId>
      <version>3.0.3</version>
  </dependency>
  ```

  替换为：
  ```xml
  <dependency>
      <groupId>com.baomidou</groupId>
      <artifactId>mybatis-plus-spring-boot3-starter</artifactId>
      <version>3.5.7</version>
  </dependency>
  ```

  > MyBatis-Plus 内置了 MyBatis 核心，两者不能同时存在。

- [ ] **步骤 2：更新 application.yml 配置节**

  将 `src/main/resources/application.yml` 中的 `mybatis:` 节替换为：

  ```yaml
  mybatis-plus:
    mapper-locations: classpath:mapper/*.xml
    configuration:
      map-underscore-to-camel-case: true
      log-impl: org.apache.ibatis.logging.stdout.StdOutImpl
  ```

  > 配置键名从 `mybatis` 改为 `mybatis-plus`，其余子项完全一致，原有 XML mapper 继续生效。

- [ ] **步骤 3：验证编译通过**

  ```bash
  mvn compile -q
  ```

  预期：BUILD SUCCESS，无报错。

- [ ] **步骤 4：提交**

  ```bash
  git add pom.xml src/main/resources/application.yml
  git commit -m "chore: replace mybatis with mybatis-plus starter"
  ```

---

### Task 2: 注册分页插件

**Files:**
- Create: `src/main/java/com/example/demo/config/MybatisPlusConfig.java`

- [ ] **步骤 1：创建配置类**

  ```java
  package com.example.demo.config;

  import com.baomidou.mybatisplus.annotation.DbType;
  import com.baomidou.mybatisplus.extension.plugins.MybatisPlusInterceptor;
  import com.baomidou.mybatisplus.extension.plugins.inner.PaginationInnerInterceptor;
  import org.springframework.context.annotation.Bean;
  import org.springframework.context.annotation.Configuration;

  @Configuration
  public class MybatisPlusConfig {

      @Bean
      public MybatisPlusInterceptor mybatisPlusInterceptor() {
          MybatisPlusInterceptor interceptor = new MybatisPlusInterceptor();
          interceptor.addInnerInterceptor(new PaginationInnerInterceptor(DbType.MYSQL));
          return interceptor;
      }
  }
  ```

- [ ] **步骤 2：验证编译**

  ```bash
  mvn compile -q
  ```

  预期：BUILD SUCCESS。

- [ ] **步骤 3：提交**

  ```bash
  git add src/main/java/com/example/demo/config/MybatisPlusConfig.java
  git commit -m "feat: register mybatis-plus pagination interceptor"
  ```

---

### Task 3: 创建 MpEmployee 实体

**Files:**
- Create: `src/main/java/com/example/demo/entity/MpEmployee.java`

- [ ] **步骤 1：创建实体类**

  ```java
  package com.example.demo.entity;

  import com.baomidou.mybatisplus.annotation.IdType;
  import com.baomidou.mybatisplus.annotation.TableId;
  import com.baomidou.mybatisplus.annotation.TableLogic;
  import com.baomidou.mybatisplus.annotation.TableName;

  import java.math.BigDecimal;
  import java.time.LocalDateTime;

  @TableName("employee")
  public class MpEmployee {

      @TableId(type = IdType.AUTO)
      private Long id;
      private String name;
      private String department;
      private String position;
      private BigDecimal salary;
      private Integer age;

      @TableLogic(value = "1", delval = "0")
      private Integer status;

      private LocalDateTime createdAt;
      private LocalDateTime updatedAt;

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
      public LocalDateTime getUpdatedAt() { return updatedAt; }
      public void setUpdatedAt(LocalDateTime updatedAt) { this.updatedAt = updatedAt; }
  }
  ```

  > `@TableLogic(value = "1", delval = "0")`：查询自动追加 `AND status = 1`；`deleteById` 执行 `UPDATE ... SET status = 0`。

- [ ] **步骤 2：提交**

  ```bash
  git add src/main/java/com/example/demo/entity/MpEmployee.java
  git commit -m "feat: add MpEmployee entity with @TableLogic"
  ```

---

### Task 4: 创建 Mapper 和 DTO

**Files:**
- Create: `src/main/java/com/example/demo/mapper/MpEmployeeMapper.java`
- Create: `src/main/java/com/example/demo/dto/MpEmployeeQuery.java`

- [ ] **步骤 1：创建 Mapper**

  ```java
  package com.example.demo.mapper;

  import com.baomidou.mybatisplus.core.mapper.BaseMapper;
  import com.example.demo.entity.MpEmployee;
  import org.apache.ibatis.annotations.Mapper;

  @Mapper
  public interface MpEmployeeMapper extends BaseMapper<MpEmployee> {
  }
  ```

  > 继承 `BaseMapper<MpEmployee>` 即获得 `selectPage`、`deleteById`、`insert` 等方法，无需写任何 SQL。

- [ ] **步骤 2：创建查询 DTO**

  ```java
  package com.example.demo.dto;

  import java.math.BigDecimal;

  public class MpEmployeeQuery {
      private int page = 1;
      private int size = 5;
      private String name;
      private String department;
      private BigDecimal minSalary;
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

- [ ] **步骤 3：提交**

  ```bash
  git add src/main/java/com/example/demo/mapper/MpEmployeeMapper.java \
          src/main/java/com/example/demo/dto/MpEmployeeQuery.java
  git commit -m "feat: add MpEmployeeMapper and MpEmployeeQuery"
  ```

---

### Task 5: 创建 Service

**Files:**
- Create: `src/main/java/com/example/demo/service/MpEmployeeService.java`
- Create: `src/main/java/com/example/demo/service/impl/MpEmployeeServiceImpl.java`

- [ ] **步骤 1：创建 Service 接口**

  ```java
  package com.example.demo.service;

  import com.baomidou.mybatisplus.core.metadata.IPage;
  import com.example.demo.dto.MpEmployeeQuery;
  import com.example.demo.entity.MpEmployee;

  public interface MpEmployeeService {
      IPage<MpEmployee> page(MpEmployeeQuery query);
      int logicDelete(Long id);
      int insert(MpEmployee employee);
  }
  ```

- [ ] **步骤 2：创建 Service 实现**

  ```java
  package com.example.demo.service.impl;

  import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
  import com.baomidou.mybatisplus.core.metadata.IPage;
  import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
  import com.example.demo.dto.MpEmployeeQuery;
  import com.example.demo.entity.MpEmployee;
  import com.example.demo.mapper.MpEmployeeMapper;
  import com.example.demo.service.MpEmployeeService;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.stereotype.Service;
  import org.springframework.util.StringUtils;

  @Service
  public class MpEmployeeServiceImpl implements MpEmployeeService {

      @Autowired
      private MpEmployeeMapper mpEmployeeMapper;

      @Override
      public IPage<MpEmployee> page(MpEmployeeQuery query) {
          LambdaQueryWrapper<MpEmployee> wrapper = new LambdaQueryWrapper<MpEmployee>()
              .like(StringUtils.hasText(query.getName()), MpEmployee::getName, query.getName())
              .eq(StringUtils.hasText(query.getDepartment()), MpEmployee::getDepartment, query.getDepartment())
              .ge(query.getMinSalary() != null, MpEmployee::getSalary, query.getMinSalary())
              .le(query.getMaxSalary() != null, MpEmployee::getSalary, query.getMaxSalary());
          return mpEmployeeMapper.selectPage(new Page<>(query.getPage(), query.getSize()), wrapper);
      }

      @Override
      public int logicDelete(Long id) {
          return mpEmployeeMapper.deleteById(id);
      }

      @Override
      public int insert(MpEmployee employee) {
          return mpEmployeeMapper.insert(employee);
      }
  }
  ```

  > `status = 1` 过滤由 `@TableLogic` 自动注入，`wrapper` 中无需手写。`deleteById` 执行 UPDATE 而非 DELETE。

- [ ] **步骤 3：验证编译**

  ```bash
  mvn compile -q
  ```

  预期：BUILD SUCCESS。

- [ ] **步骤 4：提交**

  ```bash
  git add src/main/java/com/example/demo/service/MpEmployeeService.java \
          src/main/java/com/example/demo/service/impl/MpEmployeeServiceImpl.java
  git commit -m "feat: add MpEmployeeService with pagination and logic delete"
  ```

---

### Task 6: 创建 Controller

**Files:**
- Create: `src/main/java/com/example/demo/controller/MpEmployeeController.java`

- [ ] **步骤 1：创建 Controller**

  ```java
  package com.example.demo.controller;

  import com.baomidou.mybatisplus.core.metadata.IPage;
  import com.example.demo.common.Result;
  import com.example.demo.dto.MpEmployeeQuery;
  import com.example.demo.entity.MpEmployee;
  import com.example.demo.service.MpEmployeeService;
  import org.springframework.beans.factory.annotation.Autowired;
  import org.springframework.web.bind.annotation.*;

  @RestController
  @RequestMapping("/api/mp-employee")
  public class MpEmployeeController {

      @Autowired
      private MpEmployeeService mpEmployeeService;

      /** LambdaQueryWrapper + 分页插件：多条件分页查询，@TableLogic 自动过滤已删除记录 */
      @GetMapping("/page")
      public Result<IPage<MpEmployee>> page(MpEmployeeQuery query) {
          return Result.success(mpEmployeeService.page(query));
      }

      /** @TableLogic 逻辑删除：执行 UPDATE status=0，而非 DELETE */
      @DeleteMapping("/{id}")
      public Result<Integer> logicDelete(@PathVariable Long id) {
          return Result.success(mpEmployeeService.logicDelete(id));
      }

      /** 新增员工，用于验证：新增后可查到；逻辑删除后查不到 */
      @PostMapping
      public Result<Integer> insert(@RequestBody MpEmployee employee) {
          return Result.success(mpEmployeeService.insert(employee));
      }
  }
  ```

- [ ] **步骤 2：验证编译**

  ```bash
  mvn compile -q
  ```

  预期：BUILD SUCCESS。

- [ ] **步骤 3：提交**

  ```bash
  git add src/main/java/com/example/demo/controller/MpEmployeeController.java
  git commit -m "feat: add MpEmployeeController with page/delete/insert endpoints"
  ```

---

### Task 7: 启动验证

- [ ] **步骤 1：启动应用**

  ```bash
  mvn spring-boot:run
  ```

  预期：Started DemoApplication，无报错。

- [ ] **步骤 2：分页查询（全量）**

  ```bash
  curl "http://localhost:8080/api/mp-employee/page?page=1&size=3"
  ```

  预期：返回 records 数组（只含 status=1 的记录，赵六被自动过滤），total=4，pages=2。

- [ ] **步骤 3：条件过滤分页**

  ```bash
  curl "http://localhost:8080/api/mp-employee/page?department=技术部&minSalary=15000"
  ```

  预期：只返回技术部薪资 ≥ 15000 的在职员工（张三 15000、李四 25000）。

- [ ] **步骤 4：新增一条记录**

  ```bash
  curl -X POST "http://localhost:8080/api/mp-employee" \
       -H "Content-Type: application/json" \
       -d '{"name":"测试员工","department":"技术部","salary":18000,"age":27}'
  ```

  预期：`{"code":200,"data":1}`，再调分页接口可查到该员工。

- [ ] **步骤 5：逻辑删除**

  ```bash
  # 用上一步新增的员工 ID（查分页结果获取 id）
  curl -X DELETE "http://localhost:8080/api/mp-employee/{id}"
  ```

  预期：控制台日志显示 `UPDATE employee SET status=0 WHERE id=?`（而非 DELETE），再调分页接口查不到该员工。

- [ ] **步骤 6：提交**

  ```bash
  git add .
  git commit -m "feat: mybatis-plus 分页与逻辑删除示例"
  ```
