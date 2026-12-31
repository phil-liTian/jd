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
