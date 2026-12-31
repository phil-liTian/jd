# MyBatis 动态 SQL 示例模块实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增独立的 Employee 模块，通过完整三层架构演示 MyBatis XML Mapper 中 `<if>`、`<foreach>`、`<where>`、`<set>`、`<trim>` 等动态 SQL 标签。

**Architecture:** 新建 `Employee` 实体 + `EmployeeQuery` DTO，`EmployeeMapper` 接口不含注解 SQL，所有 SQL 写在 `EmployeeMapper.xml` 中，共 6 个方法覆盖完整动态 SQL 工具箱，Service/Controller 按现有三层模式实现。

**Tech Stack:** Spring Boot 3、MyBatis（XML Mapper）、MySQL

---

## 文件清单

| 操作 | 路径 |
|------|------|
| Modify | `src/main/resources/application.yml` |
| Modify | `src/main/resources/sql/init.sql` |
| Create | `src/main/java/com/example/demo/entity/Employee.java` |
| Create | `src/main/java/com/example/demo/dto/EmployeeQuery.java` |
| Create | `src/main/java/com/example/demo/mapper/EmployeeMapper.java` |
| Create | `src/main/resources/mapper/EmployeeMapper.xml` |
| Create | `src/main/java/com/example/demo/service/EmployeeService.java` |
| Create | `src/main/java/com/example/demo/service/impl/EmployeeServiceImpl.java` |
| Create | `src/main/java/com/example/demo/controller/EmployeeController.java` |

---

## Task 1: 配置 XML Mapper 路径 + 建表 SQL

**Files:**
- Modify: `src/main/resources/application.yml`
- Modify: `src/main/resources/sql/init.sql`

- [ ] **Step 1: 在 application.yml 的 mybatis 节点下加入 mapper-locations**

`src/main/resources/application.yml` 修改后完整内容：

```yaml
spring:
  datasource:
    url: jdbc:mysql://localhost:3306/springboot_demo?useSSL=false&serverTimezone=Asia/Shanghai&allowPublicKeyRetrieval=true
    username: root
    password: Phil@1123
    driver-class-name: com.mysql.cj.jdbc.Driver
  data:
    redis:
      host: localhost
      port: 6379

mybatis:
  mapper-locations: classpath:mapper/*.xml
  configuration:
    map-underscore-to-camel-case: true
    log-impl: org.apache.ibatis.logging.stdout.StdOutImpl

server:
  port: 8080
```

- [ ] **Step 2: 在 init.sql 末尾追加 employee 建表语句**

在 `src/main/resources/sql/init.sql` 末尾追加：

```sql
-- 动态 SQL 演示：员工表
CREATE TABLE IF NOT EXISTS employee (
    id         BIGINT         NOT NULL AUTO_INCREMENT COMMENT '主键',
    name       VARCHAR(50)    NOT NULL                COMMENT '姓名',
    department VARCHAR(50)                            COMMENT '部门',
    position   VARCHAR(50)                            COMMENT '职位',
    salary     DECIMAL(10,2)                          COMMENT '薪资',
    age        INT                                    COMMENT '年龄',
    status     TINYINT        NOT NULL DEFAULT 1      COMMENT '1=在职 0=离职',
    created_at DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP           COMMENT '创建时间',
    updated_at DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP
                                       ON UPDATE CURRENT_TIMESTAMP         COMMENT '更新时间',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='员工表（动态SQL演示）';

-- 初始化演示数据（幂等）
INSERT INTO employee (id, name, department, position, salary, age, status) VALUES
    (1, '张三', '技术部', '工程师', 15000.00, 28, 1),
    (2, '李四', '技术部', '高级工程师', 25000.00, 32, 1),
    (3, '王五', '产品部', '产品经理', 20000.00, 30, 1),
    (4, '赵六', '技术部', '工程师', 12000.00, 25, 0),
    (5, '钱七', '运营部', '运营专员', 10000.00, 26, 1)
ON DUPLICATE KEY UPDATE name = VALUES(name);
```

- [ ] **Step 3: 在 MySQL 中执行新增的建表语句**

```bash
mysql -u root -pPhil@1123 springboot_demo -e "
CREATE TABLE IF NOT EXISTS employee (
    id BIGINT NOT NULL AUTO_INCREMENT,
    name VARCHAR(50) NOT NULL,
    department VARCHAR(50),
    position VARCHAR(50),
    salary DECIMAL(10,2),
    age INT,
    status TINYINT NOT NULL DEFAULT 1,
    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO employee (id, name, department, position, salary, age, status) VALUES
    (1, '张三', '技术部', '工程师', 15000.00, 28, 1),
    (2, '李四', '技术部', '高级工程师', 25000.00, 32, 1),
    (3, '王五', '产品部', '产品经理', 20000.00, 30, 1),
    (4, '赵六', '技术部', '工程师', 12000.00, 25, 0),
    (5, '钱七', '运营部', '运营专员', 10000.00, 26, 1)
ON DUPLICATE KEY UPDATE name = VALUES(name);
"
```

Expected: 无报错输出。

- [ ] **Step 4: 确认表创建成功**

```bash
mysql -u root -pPhil@1123 springboot_demo -e "SELECT * FROM employee;"
```

Expected: 返回 5 行演示数据。

- [ ] **Step 5: 提交**

```bash
git add src/main/resources/application.yml src/main/resources/sql/init.sql
git commit -m "feat: add employee table and configure mybatis xml mapper-locations"
```

---

## Task 2: 创建 Employee 实体 + EmployeeQuery DTO

**Files:**
- Create: `src/main/java/com/example/demo/entity/Employee.java`
- Create: `src/main/java/com/example/demo/dto/EmployeeQuery.java`

- [ ] **Step 1: 创建 Employee.java**

```java
package com.example.demo.entity;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class Employee {
    private Long id;
    private String name;
    private String department;
    private String position;
    private BigDecimal salary;
    private Integer age;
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

- [ ] **Step 2: 创建 EmployeeQuery.java**

```java
package com.example.demo.dto;

import java.math.BigDecimal;

public class EmployeeQuery {
    private String name;
    private String department;
    private String position;
    private Integer status;
    private BigDecimal minSalary;
    private BigDecimal maxSalary;
    private Integer minAge;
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

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/entity/Employee.java \
        src/main/java/com/example/demo/dto/EmployeeQuery.java
git commit -m "feat: add Employee entity and EmployeeQuery DTO"
```

---

## Task 3: 创建 EmployeeMapper 接口

**Files:**
- Create: `src/main/java/com/example/demo/mapper/EmployeeMapper.java`

- [ ] **Step 1: 创建 EmployeeMapper.java**

注意：接口上不写任何 SQL 注解，所有 SQL 全部在 XML 中定义。

```java
package com.example.demo.mapper;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;

import java.util.List;

@Mapper
public interface EmployeeMapper {

    List<Employee> search(EmployeeQuery query);

    List<Employee> findByIds(@Param("ids") List<Long> ids);

    int batchInsert(@Param("list") List<Employee> employees);

    int updateSelective(Employee employee);

    int deleteByIds(@Param("ids") List<Long> ids);

    long countByCondition(EmployeeQuery query);
}
```

- [ ] **Step 2: 提交**

```bash
git add src/main/java/com/example/demo/mapper/EmployeeMapper.java
git commit -m "feat: add EmployeeMapper interface"
```

---

## Task 4: 创建 EmployeeMapper.xml（核心动态 SQL）

**Files:**
- Create: `src/main/resources/mapper/EmployeeMapper.xml`

- [ ] **Step 1: 创建 mapper 目录并写入 EmployeeMapper.xml**

`src/main/resources/mapper/EmployeeMapper.xml` 完整内容：

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "http://mybatis.org/dtd/mybatis-3-mapper.dtd">

<mapper namespace="com.example.demo.mapper.EmployeeMapper">

    <!--
        演示 <where> + <if>：
        <where> 在有条件时自动加 WHERE，并去掉第一个多余的 AND/OR。
        每个 <if> 在 test 为真时才拼入对应 SQL 片段。
        所有条件均为空时查全表。
    -->
    <select id="search" resultType="com.example.demo.entity.Employee">
        SELECT * FROM employee
        <where>
            <if test="name != null and name != ''">
                AND name LIKE CONCAT('%', #{name}, '%')
            </if>
            <if test="department != null and department != ''">
                AND department = #{department}
            </if>
            <if test="position != null and position != ''">
                AND position = #{position}
            </if>
            <if test="status != null">
                AND status = #{status}
            </if>
            <if test="minSalary != null">
                AND salary &gt;= #{minSalary}
            </if>
            <if test="maxSalary != null">
                AND salary &lt;= #{maxSalary}
            </if>
            <if test="minAge != null">
                AND age &gt;= #{minAge}
            </if>
            <if test="maxAge != null">
                AND age &lt;= #{maxAge}
            </if>
        </where>
    </select>

    <!--
        演示 <foreach> IN 查询：
        collection="ids" 对应 @Param("ids")；
        open/close 生成括号，separator 生成逗号。
    -->
    <select id="findByIds" resultType="com.example.demo.entity.Employee">
        SELECT * FROM employee
        WHERE id IN
        <foreach collection="ids" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
    </select>

    <!--
        演示 <foreach> 批量 INSERT：
        collection="list" 对应 @Param("list")；
        每次迭代生成一组 VALUES，separator="," 在各组之间加逗号。
    -->
    <insert id="batchInsert" useGeneratedKeys="true" keyProperty="id">
        INSERT INTO employee (name, department, position, salary, age, status)
        VALUES
        <foreach collection="list" item="e" separator=",">
            (#{e.name}, #{e.department}, #{e.position}, #{e.salary}, #{e.age}, #{e.status})
        </foreach>
    </insert>

    <!--
        演示 <set> + <if> 动态 UPDATE：
        <set> 自动加 SET 关键字，并去掉最后一个多余的逗号。
        只有传入非 null 的字段才会被更新，其余字段保持不变。
    -->
    <update id="updateSelective">
        UPDATE employee
        <set>
            <if test="name != null">name = #{name},</if>
            <if test="department != null">department = #{department},</if>
            <if test="position != null">position = #{position},</if>
            <if test="salary != null">salary = #{salary},</if>
            <if test="age != null">age = #{age},</if>
            <if test="status != null">status = #{status},</if>
        </set>
        WHERE id = #{id}
    </update>

    <!--
        演示 <foreach> 批量 DELETE：
        与 findByIds 结构相同，展示 <foreach> IN 的通用性。
    -->
    <delete id="deleteByIds">
        DELETE FROM employee
        WHERE id IN
        <foreach collection="ids" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
    </delete>

    <!--
        演示 <trim>：
        <trim prefix="WHERE" prefixOverrides="AND |OR "> 等价于 <where>，
        但语义更通用——prefix 指定前缀，prefixOverrides 指定要去掉的冗余前缀。
        此处故意用 <trim> 替代 <where> 来展示两者的等价关系。
    -->
    <select id="countByCondition" resultType="long">
        SELECT COUNT(*) FROM employee
        <trim prefix="WHERE" prefixOverrides="AND |OR ">
            <if test="name != null and name != ''">
                AND name LIKE CONCAT('%', #{name}, '%')
            </if>
            <if test="department != null and department != ''">
                AND department = #{department}
            </if>
            <if test="position != null and position != ''">
                AND position = #{position}
            </if>
            <if test="status != null">
                AND status = #{status}
            </if>
            <if test="minSalary != null">
                AND salary &gt;= #{minSalary}
            </if>
            <if test="maxSalary != null">
                AND salary &lt;= #{maxSalary}
            </if>
            <if test="minAge != null">
                AND age &gt;= #{minAge}
            </if>
            <if test="maxAge != null">
                AND age &lt;= #{maxAge}
            </if>
        </trim>
    </select>

</mapper>
```

- [ ] **Step 2: 编译验证 XML 语法正确**

```bash
mvn compile -q
```

Expected: BUILD SUCCESS，无报错。

- [ ] **Step 3: 提交**

```bash
git add src/main/resources/mapper/EmployeeMapper.xml
git commit -m "feat: add EmployeeMapper.xml with dynamic SQL examples (if/foreach/where/set/trim)"
```

---

## Task 5: 创建 EmployeeService 接口 + 实现

**Files:**
- Create: `src/main/java/com/example/demo/service/EmployeeService.java`
- Create: `src/main/java/com/example/demo/service/impl/EmployeeServiceImpl.java`

- [ ] **Step 1: 创建 EmployeeService.java 接口**

```java
package com.example.demo.service;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;

import java.util.List;

public interface EmployeeService {

    List<Employee> search(EmployeeQuery query);

    List<Employee> findByIds(List<Long> ids);

    int batchInsert(List<Employee> employees);

    int updateSelective(Employee employee);

    int deleteByIds(List<Long> ids);

    long countByCondition(EmployeeQuery query);
}
```

- [ ] **Step 2: 创建 EmployeeServiceImpl.java**

```java
package com.example.demo.service.impl;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import com.example.demo.mapper.EmployeeMapper;
import com.example.demo.service.EmployeeService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class EmployeeServiceImpl implements EmployeeService {

    @Autowired
    private EmployeeMapper employeeMapper;

    @Override
    public List<Employee> search(EmployeeQuery query) {
        return employeeMapper.search(query);
    }

    @Override
    public List<Employee> findByIds(List<Long> ids) {
        return employeeMapper.findByIds(ids);
    }

    @Override
    public int batchInsert(List<Employee> employees) {
        return employeeMapper.batchInsert(employees);
    }

    @Override
    public int updateSelective(Employee employee) {
        return employeeMapper.updateSelective(employee);
    }

    @Override
    public int deleteByIds(List<Long> ids) {
        return employeeMapper.deleteByIds(ids);
    }

    @Override
    public long countByCondition(EmployeeQuery query) {
        return employeeMapper.countByCondition(query);
    }
}
```

- [ ] **Step 3: 编译验证**

```bash
mvn compile -q
```

Expected: BUILD SUCCESS。

- [ ] **Step 4: 提交**

```bash
git add src/main/java/com/example/demo/service/EmployeeService.java \
        src/main/java/com/example/demo/service/impl/EmployeeServiceImpl.java
git commit -m "feat: add EmployeeService and EmployeeServiceImpl"
```

---

## Task 6: 创建 EmployeeController + 全链路验证

**Files:**
- Create: `src/main/java/com/example/demo/controller/EmployeeController.java`

- [ ] **Step 1: 创建 EmployeeController.java**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import com.example.demo.service.EmployeeService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/employee")
public class EmployeeController {

    @Autowired
    private EmployeeService employeeService;

    /** <where> + <if>：多条件可选搜索，不传的条件不参与过滤 */
    @GetMapping("/search")
    public Result<List<Employee>> search(EmployeeQuery query) {
        return Result.success(employeeService.search(query));
    }

    /** <foreach> IN：批量按 ID 查询，?ids=1,2,3 */
    @GetMapping("/batch")
    public Result<List<Employee>> findByIds(@RequestParam List<Long> ids) {
        return Result.success(employeeService.findByIds(ids));
    }

    /** <foreach> VALUES：批量插入 */
    @PostMapping("/batch")
    public Result<Integer> batchInsert(@RequestBody List<Employee> employees) {
        return Result.success(employeeService.batchInsert(employees));
    }

    /** <set> + <if>：只更新请求体中非 null 的字段 */
    @PutMapping("/{id}")
    public Result<Integer> updateSelective(@PathVariable Long id, @RequestBody Employee employee) {
        employee.setId(id);
        return Result.success(employeeService.updateSelective(employee));
    }

    /** <foreach> IN：批量删除，?ids=1,2,3 */
    @DeleteMapping("/batch")
    public Result<Integer> deleteByIds(@RequestParam List<Long> ids) {
        return Result.success(employeeService.deleteByIds(ids));
    }

    /** <trim>：统计符合条件的记录数，参数同 /search */
    @GetMapping("/count")
    public Result<Long> count(EmployeeQuery query) {
        return Result.success(employeeService.countByCondition(query));
    }
}
```

- [ ] **Step 2: 启动应用**

```bash
mvn spring-boot:run
```

Expected: 应用启动成功，端口 8080，无报错。

- [ ] **Step 3: 验证 search（<where> + <if>）**

```bash
# 不传任何条件 → 返回全部 5 条
curl -s "http://localhost:8080/employee/search" | python3 -m json.tool

# 只过滤技术部在职员工
curl -s "http://localhost:8080/employee/search?department=技术部&status=1" | python3 -m json.tool
```

Expected: 第一个返回 5 条，第二个返回张三、李四（id 1、2）。

- [ ] **Step 4: 验证 findByIds（<foreach> IN）**

```bash
curl -s "http://localhost:8080/employee/batch?ids=1,3,5" | python3 -m json.tool
```

Expected: 返回 id 为 1、3、5 的 3 条记录。

- [ ] **Step 5: 验证 batchInsert（<foreach> VALUES）**

```bash
curl -s -X POST "http://localhost:8080/employee/batch" \
  -H "Content-Type: application/json" \
  -d '[{"name":"测试A","department":"技术部","position":"实习生","salary":6000,"age":22,"status":1},{"name":"测试B","department":"运营部","position":"运营专员","salary":8000,"age":24,"status":1}]' | python3 -m json.tool
```

Expected: `data: 2`（插入 2 行）。

- [ ] **Step 6: 验证 updateSelective（<set> + <if>）**

```bash
# 只更新张三的薪资，其他字段不变
curl -s -X PUT "http://localhost:8080/employee/1" \
  -H "Content-Type: application/json" \
  -d '{"salary":18000}' | python3 -m json.tool

# 查询验证
curl -s "http://localhost:8080/employee/batch?ids=1" | python3 -m json.tool
```

Expected: update 返回 `data: 1`；查询返回张三 salary=18000，name/department 等字段不变。

- [ ] **Step 7: 验证 count（<trim>）**

```bash
# 统计技术部员工数
curl -s "http://localhost:8080/employee/count?department=技术部" | python3 -m json.tool

# 统计薪资 10000~20000 的员工数
curl -s "http://localhost:8080/employee/count?minSalary=10000&maxSalary=20000" | python3 -m json.tool
```

Expected: 第一个返回技术部员工数（含离职），第二个返回薪资区间内的员工数。

- [ ] **Step 8: 验证 deleteByIds（<foreach> IN）**

```bash
# 删除刚刚批量插入的测试数据（假设 id 为 6、7）
curl -s -X DELETE "http://localhost:8080/employee/batch?ids=6,7" | python3 -m json.tool
```

Expected: `data: 2`。

- [ ] **Step 9: 提交**

```bash
git add src/main/java/com/example/demo/controller/EmployeeController.java
git commit -m "feat: add EmployeeController with dynamic SQL demo endpoints"
```
