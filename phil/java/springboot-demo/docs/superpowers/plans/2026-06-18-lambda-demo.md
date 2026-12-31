# Lambda & 函数式接口示例 实现计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 新增 Lambda 和函数式接口演示模块，包含 6 个基础接口演示和 7 个 Stream 业务场景演示，全部通过 HTTP 接口访问，零数据库依赖。

**Architecture:** Service 层持有硬编码的 EmployeeRow 数据，两个 Controller 分别暴露 `/api/lambda/basic/*` 和 `/api/lambda/stream/*` 路由，均返回 `Result<Map<String, Object>>`，不修改任何现有文件。

**Tech Stack:** Spring Boot 3, Java 17, JUnit 5, Mockito, Spring MVC Test

---

## 文件结构

| 操作 | 路径 |
|------|------|
| 新建 | `src/main/java/com/example/demo/service/LambdaDemoService.java` |
| 新建 | `src/main/java/com/example/demo/service/impl/LambdaDemoServiceImpl.java` |
| 新建 | `src/main/java/com/example/demo/controller/LambdaBasicController.java` |
| 新建 | `src/main/java/com/example/demo/controller/LambdaStreamController.java` |
| 新建 | `src/test/java/com/example/demo/service/LambdaDemoServiceTest.java` |
| 新建 | `src/test/java/com/example/demo/controller/LambdaBasicControllerTest.java` |
| 新建 | `src/test/java/com/example/demo/controller/LambdaStreamControllerTest.java` |

---

## Task 1：定义 Service 接口 + 编写 Service 测试（红）

**Files:**
- Create: `src/main/java/com/example/demo/service/LambdaDemoService.java`
- Create: `src/test/java/com/example/demo/service/LambdaDemoServiceTest.java`

- [ ] **Step 1: 创建 LambdaDemoService 接口**

```java
package com.example.demo.service;

import java.util.Map;

public interface LambdaDemoService {
    Map<String, Object> functionDemo();
    Map<String, Object> predicateDemo();
    Map<String, Object> consumerDemo();
    Map<String, Object> supplierDemo();
    Map<String, Object> bifunctionDemo();
    Map<String, Object> comparatorDemo();
    Map<String, Object> filterDemo();
    Map<String, Object> mapDemo();
    Map<String, Object> groupDemo();
    Map<String, Object> statsDemo();
    Map<String, Object> sortDemo();
    Map<String, Object> flatMapDemo();
    Map<String, Object> reduceDemo();
}
```

- [ ] **Step 2: 编写 Service 测试（此时编译会失败，因为 ServiceImpl 不存在）**

```java
package com.example.demo.service;

import com.example.demo.service.impl.LambdaDemoServiceImpl;
import org.junit.jupiter.api.Test;

import java.util.List;
import java.util.Map;

import static org.junit.jupiter.api.Assertions.*;

class LambdaDemoServiceTest {

    private final LambdaDemoService service = new LambdaDemoServiceImpl();

    @Test
    void functionDemo_containsUpperCaseAndChaining() {
        Map<String, Object> result = service.functionDemo();
        assertEquals("HELLO", result.get("upperCase"));
        assertEquals(5, result.get("trimThenLength"));
        assertEquals(13, result.get("doubleThenAdd_5")); // 5*2+3=13
    }

    @Test
    void predicateDemo_containsTestResults() {
        Map<String, Object> result = service.predicateDemo();
        assertEquals(false, result.get("longerThan5_hello"));
        assertEquals(true, result.get("longerThan5_helloWorld"));
        assertEquals(true, result.get("and"));   // "HelloWorld".length>5 && startsWith("H")
        assertEquals(true, result.get("negate")); // !("hello".length>5)
    }

    @Test
    void consumerDemo_consumesAllElements() {
        Map<String, Object> result = service.consumerDemo();
        List<?> upper = (List<?>) result.get("upperNames");
        assertEquals(3, upper.size());
        assertEquals("ALICE", upper.get(0));
        List<?> log = (List<?>) result.get("log");
        assertEquals(3, log.size());
        assertTrue(((String) log.get(0)).startsWith("consumed:"));
    }

    @Test
    void supplierDemo_generatesValues() {
        Map<String, Object> result = service.supplierDemo();
        assertEquals("Hello, World!", result.get("greeting"));
        assertEquals(1, result.get("listSize"));
        assertNotNull(result.get("generatedAt"));
    }

    @Test
    void bifunctionDemo_combinesTwoParams() {
        Map<String, Object> result = service.bifunctionDemo();
        assertEquals("hahaha", result.get("repeat"));
        assertEquals("result=7", result.get("andThen"));
    }

    @Test
    void comparatorDemo_sortsCorrectly() {
        Map<String, Object> result = service.comparatorDemo();
        List<?> natural = (List<?>) result.get("naturalOrder");
        assertEquals("apple", natural.get(0));
        List<?> reversed = (List<?>) result.get("reversed");
        assertEquals("date", reversed.get(0));
    }

    @Test
    void filterDemo_excludesInactiveEmployees() {
        Map<String, Object> result = service.filterDemo();
        List<?> active = (List<?>) result.get("activeEmployees");
        assertFalse(active.isEmpty());
        assertFalse(active.contains("赵六")); // status=0，离职
        assertFalse(active.contains("周十")); // status=0，离职
    }

    @Test
    void mapDemo_extractsAllNames() {
        Map<String, Object> result = service.mapDemo();
        List<?> names = (List<?>) result.get("names");
        assertEquals(8, names.size());
        assertTrue(names.contains("张三"));
        assertTrue(names.contains("吴九"));
    }

    @Test
    void groupDemo_groupsByDepartment() {
        Map<String, Object> result = service.groupDemo();
        Map<?, ?> byDept = (Map<?, ?>) result.get("byDepartment");
        assertTrue(byDept.containsKey("工程"));
        assertTrue(byDept.containsKey("产品"));
        assertTrue(byDept.containsKey("运营"));
    }

    @Test
    void statsDemo_containsAllEmployeeCount() {
        Map<String, Object> result = service.statsDemo();
        Map<?, ?> stats = (Map<?, ?>) result.get("salaryStats");
        assertEquals(8L, stats.get("count"));
    }

    @Test
    void sortDemo_highestSalaryFirst() {
        Map<String, Object> result = service.sortDemo();
        List<?> bySalaryDesc = (List<?>) result.get("bySalaryDesc");
        assertTrue(((String) bySalaryDesc.get(0)).startsWith("吴九")); // 35000 最高
    }

    @Test
    void flatMapDemo_deduplicatesSkills() {
        Map<String, Object> result = service.flatMapDemo();
        List<?> unique = (List<?>) result.get("uniqueSkills_sorted");
        // Java 在多个员工中出现，去重后只有一个
        assertEquals(1, unique.stream().filter("Java"::equals).count());
    }

    @Test
    void reduceDemo_highestPaidIsWuJiu() {
        Map<String, Object> result = service.reduceDemo();
        assertNotNull(result.get("totalSalary"));
        assertTrue(((String) result.get("highestPaid")).startsWith("吴九"));
    }
}
```

- [ ] **Step 3: 运行测试确认编译失败**

```bash
mvn test -Dtest=LambdaDemoServiceTest
```

期望：编译错误 `cannot find symbol: class LambdaDemoServiceImpl`

---

## Task 2：实现 LambdaDemoServiceImpl（绿）

**Files:**
- Create: `src/main/java/com/example/demo/service/impl/LambdaDemoServiceImpl.java`

- [ ] **Step 1: 创建 LambdaDemoServiceImpl**

```java
package com.example.demo.service.impl;

import com.example.demo.service.LambdaDemoService;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.*;
import java.util.function.*;
import java.util.stream.Collectors;

@Service
public class LambdaDemoServiceImpl implements LambdaDemoService {

    public static class EmployeeRow {
        public final Long id;
        public final String name;
        public final String department;
        public final String position;
        public final BigDecimal salary;
        public final Integer age;
        public final Integer status; // 1=在职, 0=离职
        public final List<String> skills;

        public EmployeeRow(Long id, String name, String department, String position,
                           BigDecimal salary, Integer age, Integer status, List<String> skills) {
            this.id = id;
            this.name = name;
            this.department = department;
            this.position = position;
            this.salary = salary;
            this.age = age;
            this.status = status;
            this.skills = skills;
        }
    }

    private static final List<EmployeeRow> EMPLOYEES = List.of(
        new EmployeeRow(1L, "张三", "工程", "后端工程师", new BigDecimal("18000"), 28, 1, List.of("Java", "Spring", "MySQL")),
        new EmployeeRow(2L, "李四", "工程", "前端工程师", new BigDecimal("15000"), 26, 1, List.of("Vue", "TypeScript", "CSS")),
        new EmployeeRow(3L, "王五", "产品", "产品经理",   new BigDecimal("20000"), 32, 1, List.of("Axure", "SQL")),
        new EmployeeRow(4L, "赵六", "产品", "产品助理",   new BigDecimal("8000"),  24, 0, List.of("Axure")),
        new EmployeeRow(5L, "陈七", "运营", "运营主管",   new BigDecimal("22000"), 35, 1, List.of("Excel", "SQL", "Python")),
        new EmployeeRow(6L, "林八", "运营", "运营专员",   new BigDecimal("9000"),  23, 1, List.of("Excel", "PS")),
        new EmployeeRow(7L, "吴九", "工程", "架构师",     new BigDecimal("35000"), 40, 1, List.of("Java", "Go", "Kubernetes", "MySQL")),
        new EmployeeRow(8L, "周十", "工程", "测试工程师", new BigDecimal("12000"), 29, 0, List.of("Selenium", "Java", "Python"))
    );

    // ===== 基础函数式接口 =====

    @Override
    public Map<String, Object> functionDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        Function<String, String> toUpper = String::toUpperCase;
        result.put("upperCase", toUpper.apply("hello"));

        Function<String, String> trim = String::trim;
        Function<String, Integer> trimThenLength = trim.andThen(String::length);
        result.put("trimThenLength", trimThenLength.apply("  hello  "));

        Function<Integer, Integer> doubleIt = x -> x * 2;
        Function<Integer, Integer> addThree = x -> x + 3;
        result.put("compose_result", addThree.compose(doubleIt).apply(5)); // compose: addThree(doubleIt(5)) = 5*2+3=13
        return result;
    }

    @Override
    public Map<String, Object> predicateDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        Predicate<String> longerThan5 = s -> s.length() > 5;
        Predicate<String> startsWithH = s -> s.startsWith("H");
        result.put("longerThan5_hello", longerThan5.test("hello"));
        result.put("longerThan5_helloWorld", longerThan5.test("helloWorld"));
        result.put("and", longerThan5.and(startsWithH).test("HelloWorld"));
        result.put("or", longerThan5.or(startsWithH).test("Hi"));
        result.put("negate", longerThan5.negate().test("hello"));
        return result;
    }

    @Override
    public Map<String, Object> consumerDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        List<String> upper = new ArrayList<>();
        List<String> log = new ArrayList<>();
        Consumer<String> toUpperConsumer = s -> upper.add(s.toUpperCase());
        Consumer<String> logConsumer = s -> log.add("consumed: " + s);
        List.of("alice", "bob", "charlie").forEach(toUpperConsumer.andThen(logConsumer));
        result.put("upperNames", upper);
        result.put("log", log);
        return result;
    }

    @Override
    public Map<String, Object> supplierDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        Supplier<String> greeting = () -> "Hello, World!";
        result.put("greeting", greeting.get());
        Supplier<List<String>> defaultList = ArrayList::new;
        List<String> list = defaultList.get();
        list.add("item1");
        result.put("listSize", list.size());
        Supplier<LocalDateTime> now = LocalDateTime::now;
        result.put("generatedAt", now.get().toString());
        return result;
    }

    @Override
    public Map<String, Object> bifunctionDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        BiFunction<String, Integer, String> repeat = (s, n) -> s.repeat(n);
        result.put("repeat", repeat.apply("ha", 3));
        BiFunction<Integer, Integer, Integer> add = Integer::sum;
        result.put("andThen", add.andThen(i -> "result=" + i).apply(3, 4));
        return result;
    }

    @Override
    public Map<String, Object> comparatorDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        List<String> words = new ArrayList<>(List.of("banana", "apple", "cherry", "date"));
        words.sort(Comparator.naturalOrder());
        result.put("naturalOrder", new ArrayList<>(words));
        words.sort(Comparator.comparingInt(String::length).thenComparing(Comparator.naturalOrder()));
        result.put("byLengthThenAlpha", new ArrayList<>(words));
        words.sort(Comparator.reverseOrder());
        result.put("reversed", new ArrayList<>(words));
        return result;
    }

    // ===== Stream 业务场景 =====

    @Override
    public Map<String, Object> filterDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("activeEmployees", EMPLOYEES.stream()
            .filter(e -> e.status == 1)
            .map(e -> e.name)
            .collect(Collectors.toList()));
        result.put("salaryAbove15000", EMPLOYEES.stream()
            .filter(e -> e.salary.compareTo(new BigDecimal("15000")) > 0)
            .map(e -> e.name + "(" + e.salary + ")")
            .collect(Collectors.toList()));
        result.put("activeAndSalaryAbove10000_count", EMPLOYEES.stream()
            .filter(e -> e.status == 1 && e.salary.compareTo(new BigDecimal("10000")) > 0)
            .count());
        return result;
    }

    @Override
    public Map<String, Object> mapDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("names", EMPLOYEES.stream()
            .map(e -> e.name)
            .collect(Collectors.toList()));
        result.put("salaryAfter10PercentRaise", EMPLOYEES.stream()
            .filter(e -> e.status == 1)
            .map(e -> e.name + ": " + e.salary.multiply(new BigDecimal("1.1")).setScale(0, RoundingMode.HALF_UP))
            .collect(Collectors.toList()));
        result.put("nameLengths", EMPLOYEES.stream()
            .collect(Collectors.toMap(e -> e.name, e -> e.name.length())));
        return result;
    }

    @Override
    public Map<String, Object> groupDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("byDepartment", EMPLOYEES.stream()
            .collect(Collectors.groupingBy(
                e -> e.department,
                Collectors.mapping(e -> e.name, Collectors.toList()))));
        result.put("countByDepartment", EMPLOYEES.stream()
            .collect(Collectors.groupingBy(e -> e.department, Collectors.counting())));
        return result;
    }

    @Override
    public Map<String, Object> statsDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("avgSalaryByDept", EMPLOYEES.stream()
            .filter(e -> e.status == 1)
            .collect(Collectors.groupingBy(
                e -> e.department,
                Collectors.averagingDouble(e -> e.salary.doubleValue()))));
        DoubleSummaryStatistics stats = EMPLOYEES.stream()
            .mapToDouble(e -> e.salary.doubleValue())
            .summaryStatistics();
        Map<String, Object> summary = new LinkedHashMap<>();
        summary.put("count", stats.getCount());
        summary.put("min", stats.getMin());
        summary.put("max", stats.getMax());
        summary.put("avg", stats.getAverage());
        summary.put("sum", stats.getSum());
        result.put("salaryStats", summary);
        return result;
    }

    @Override
    public Map<String, Object> sortDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("bySalaryDesc", EMPLOYEES.stream()
            .sorted(Comparator.comparing((EmployeeRow e) -> e.salary).reversed())
            .map(e -> e.name + "(" + e.salary + ")")
            .collect(Collectors.toList()));
        result.put("byDeptThenSalaryDesc", EMPLOYEES.stream()
            .sorted(Comparator.comparing((EmployeeRow e) -> e.department)
                .thenComparing(Comparator.comparing((EmployeeRow e) -> e.salary).reversed()))
            .map(e -> e.department + "-" + e.name + "(" + e.salary + ")")
            .collect(Collectors.toList()));
        return result;
    }

    @Override
    public Map<String, Object> flatMapDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("allSkills_withDuplicates", EMPLOYEES.stream()
            .flatMap(e -> e.skills.stream())
            .collect(Collectors.toList()));
        result.put("uniqueSkills_sorted", EMPLOYEES.stream()
            .flatMap(e -> e.skills.stream())
            .distinct()
            .sorted()
            .collect(Collectors.toList()));
        result.put("skillsByDept", EMPLOYEES.stream()
            .collect(Collectors.groupingBy(
                e -> e.department,
                Collectors.flatMapping(e -> e.skills.stream(), Collectors.toList()))));
        return result;
    }

    @Override
    public Map<String, Object> reduceDemo() {
        Map<String, Object> result = new LinkedHashMap<>();
        result.put("totalSalary", EMPLOYEES.stream()
            .map(e -> e.salary)
            .reduce(BigDecimal.ZERO, BigDecimal::add));
        result.put("highestPaid", EMPLOYEES.stream()
            .reduce((a, b) -> a.salary.compareTo(b.salary) >= 0 ? a : b)
            .map(e -> e.name + "(" + e.salary + ")")
            .orElse("none"));
        result.put("totalAge", EMPLOYEES.stream()
            .mapToInt(e -> e.age)
            .reduce(0, Integer::sum));
        return result;
    }
}
```

- [ ] **Step 2: 运行 Service 测试验证全部通过**

```bash
mvn test -Dtest=LambdaDemoServiceTest
```

期望：13 个测试全部 PASS

- [ ] **Step 3: 提交**

```bash
git add src/main/java/com/example/demo/service/LambdaDemoService.java \
        src/main/java/com/example/demo/service/impl/LambdaDemoServiceImpl.java \
        src/test/java/com/example/demo/service/LambdaDemoServiceTest.java
git commit -m "feat: Lambda 函数式接口 Service 层实现与测试"
```

---

## Task 3：实现 LambdaBasicController + 测试

**Files:**
- Create: `src/main/java/com/example/demo/controller/LambdaBasicController.java`
- Create: `src/test/java/com/example/demo/controller/LambdaBasicControllerTest.java`

- [ ] **Step 1: 编写 Controller 测试（红）**

```java
package com.example.demo.controller;

import com.example.demo.service.LambdaDemoService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;
import java.util.Map;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(LambdaBasicController.class)
class LambdaBasicControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LambdaDemoService lambdaDemoService;

    @Test
    void function_returns200WithData() throws Exception {
        when(lambdaDemoService.functionDemo()).thenReturn(Map.of("upperCase", "HELLO"));
        mockMvc.perform(get("/api/lambda/basic/function"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.upperCase").value("HELLO"));
    }

    @Test
    void predicate_returns200() throws Exception {
        when(lambdaDemoService.predicateDemo()).thenReturn(Map.of("negate", true));
        mockMvc.perform(get("/api/lambda/basic/predicate"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void consumer_returns200() throws Exception {
        when(lambdaDemoService.consumerDemo()).thenReturn(Map.of("upperNames", List.of("ALICE")));
        mockMvc.perform(get("/api/lambda/basic/consumer"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void supplier_returns200() throws Exception {
        when(lambdaDemoService.supplierDemo()).thenReturn(Map.of("greeting", "Hello, World!"));
        mockMvc.perform(get("/api/lambda/basic/supplier"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void bifunction_returns200() throws Exception {
        when(lambdaDemoService.bifunctionDemo()).thenReturn(Map.of("repeat", "hahaha"));
        mockMvc.perform(get("/api/lambda/basic/bifunction"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void comparator_returns200() throws Exception {
        when(lambdaDemoService.comparatorDemo()).thenReturn(Map.of("naturalOrder", List.of("apple")));
        mockMvc.perform(get("/api/lambda/basic/comparator"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

```bash
mvn test -Dtest=LambdaBasicControllerTest
```

期望：FAIL，`LambdaBasicController` 类不存在

- [ ] **Step 3: 实现 LambdaBasicController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.LambdaDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@RestController
@RequestMapping("/api/lambda/basic")
public class LambdaBasicController {

    @Autowired
    private LambdaDemoService lambdaDemoService;

    /** Function<T,R>：转换、andThen、compose */
    @GetMapping("/function")
    public Result<Map<String, Object>> function() {
        return Result.success(lambdaDemoService.functionDemo());
    }

    /** Predicate<T>：判断、and、or、negate */
    @GetMapping("/predicate")
    public Result<Map<String, Object>> predicate() {
        return Result.success(lambdaDemoService.predicateDemo());
    }

    /** Consumer<T>：消费、andThen 链式 */
    @GetMapping("/consumer")
    public Result<Map<String, Object>> consumer() {
        return Result.success(lambdaDemoService.consumerDemo());
    }

    /** Supplier<T>：懒加载生成值 */
    @GetMapping("/supplier")
    public Result<Map<String, Object>> supplier() {
        return Result.success(lambdaDemoService.supplierDemo());
    }

    /** BiFunction<T,U,R>：双参数转换、andThen */
    @GetMapping("/bifunction")
    public Result<Map<String, Object>> bifunction() {
        return Result.success(lambdaDemoService.bifunctionDemo());
    }

    /** Comparator<T>：多字段排序、thenComparing、reversed */
    @GetMapping("/comparator")
    public Result<Map<String, Object>> comparator() {
        return Result.success(lambdaDemoService.comparatorDemo());
    }
}
```

- [ ] **Step 4: 运行测试确认通过**

```bash
mvn test -Dtest=LambdaBasicControllerTest
```

期望：6 个测试全部 PASS

- [ ] **Step 5: 提交**

```bash
git add src/main/java/com/example/demo/controller/LambdaBasicController.java \
        src/test/java/com/example/demo/controller/LambdaBasicControllerTest.java
git commit -m "feat: Lambda 基础函数式接口 Controller（Function/Predicate/Consumer/Supplier/BiFunction/Comparator）"
```

---

## Task 4：实现 LambdaStreamController + 测试

**Files:**
- Create: `src/main/java/com/example/demo/controller/LambdaStreamController.java`
- Create: `src/test/java/com/example/demo/controller/LambdaStreamControllerTest.java`

- [ ] **Step 1: 编写 Controller 测试（红）**

```java
package com.example.demo.controller;

import com.example.demo.service.LambdaDemoService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;
import java.util.Map;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(LambdaStreamController.class)
class LambdaStreamControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LambdaDemoService lambdaDemoService;

    @Test
    void filter_returns200() throws Exception {
        when(lambdaDemoService.filterDemo()).thenReturn(Map.of("activeEmployees", List.of("张三")));
        mockMvc.perform(get("/api/lambda/stream/filter"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void map_returns200() throws Exception {
        when(lambdaDemoService.mapDemo()).thenReturn(Map.of("names", List.of("张三")));
        mockMvc.perform(get("/api/lambda/stream/map"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void group_returns200() throws Exception {
        when(lambdaDemoService.groupDemo()).thenReturn(
            Map.of("byDepartment", Map.of("工程", List.of("张三"))));
        mockMvc.perform(get("/api/lambda/stream/group"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void stats_returns200() throws Exception {
        when(lambdaDemoService.statsDemo()).thenReturn(
            Map.of("salaryStats", Map.of("count", 8L)));
        mockMvc.perform(get("/api/lambda/stream/stats"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void sort_returns200() throws Exception {
        when(lambdaDemoService.sortDemo()).thenReturn(
            Map.of("bySalaryDesc", List.of("吴九(35000)")));
        mockMvc.perform(get("/api/lambda/stream/sort"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void flatmap_returns200() throws Exception {
        when(lambdaDemoService.flatMapDemo()).thenReturn(
            Map.of("uniqueSkills_sorted", List.of("Java")));
        mockMvc.perform(get("/api/lambda/stream/flatmap"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void reduce_returns200() throws Exception {
        when(lambdaDemoService.reduceDemo()).thenReturn(
            Map.of("highestPaid", "吴九(35000)"));
        mockMvc.perform(get("/api/lambda/stream/reduce"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

```bash
mvn test -Dtest=LambdaStreamControllerTest
```

期望：FAIL，`LambdaStreamController` 类不存在

- [ ] **Step 3: 实现 LambdaStreamController**

```java
package com.example.demo.controller;

import com.example.demo.common.Result;
import com.example.demo.service.LambdaDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.Map;

@RestController
@RequestMapping("/api/lambda/stream")
public class LambdaStreamController {

    @Autowired
    private LambdaDemoService lambdaDemoService;

    /** filter：按条件过滤员工 */
    @GetMapping("/filter")
    public Result<Map<String, Object>> filter() {
        return Result.success(lambdaDemoService.filterDemo());
    }

    /** map：提取字段、转换值 */
    @GetMapping("/map")
    public Result<Map<String, Object>> map() {
        return Result.success(lambdaDemoService.mapDemo());
    }

    /** groupingBy：按部门分组 */
    @GetMapping("/group")
    public Result<Map<String, Object>> group() {
        return Result.success(lambdaDemoService.groupDemo());
    }

    /** summarizingDouble / averagingDouble：薪资统计 */
    @GetMapping("/stats")
    public Result<Map<String, Object>> stats() {
        return Result.success(lambdaDemoService.statsDemo());
    }

    /** sorted + Comparator：多字段排序 */
    @GetMapping("/sort")
    public Result<Map<String, Object>> sort() {
        return Result.success(lambdaDemoService.sortDemo());
    }

    /** flatMap：展开技能标签并去重 */
    @GetMapping("/flatmap")
    public Result<Map<String, Object>> flatmap() {
        return Result.success(lambdaDemoService.flatMapDemo());
    }

    /** reduce：薪资汇总、最高薪员工 */
    @GetMapping("/reduce")
    public Result<Map<String, Object>> reduce() {
        return Result.success(lambdaDemoService.reduceDemo());
    }
}
```

- [ ] **Step 4: 运行所有新增测试确认全部通过**

```bash
mvn test -Dtest="LambdaDemoServiceTest,LambdaBasicControllerTest,LambdaStreamControllerTest"
```

期望：26 个测试（13+6+7）全部 PASS

- [ ] **Step 5: 提交**

```bash
git add src/main/java/com/example/demo/controller/LambdaStreamController.java \
        src/test/java/com/example/demo/controller/LambdaStreamControllerTest.java
git commit -m "feat: Lambda Stream 业务场景 Controller（filter/map/group/stats/sort/flatmap/reduce）"
```
