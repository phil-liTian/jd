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
        assertEquals(13, result.get("compose_result")); // compose: addThree(doubleIt(5)) = 5*2+3=13
    }

    @Test
    void predicateDemo_containsTestResults() {
        Map<String, Object> result = service.predicateDemo();
        assertEquals(false, result.get("longerThan5_hello"));
        assertEquals(true, result.get("longerThan5_helloWorld"));
        assertEquals(true, result.get("and"));   // "HelloWorld".length>5 && startsWith("H")
        assertEquals(true, result.get("or"));    // "Hi".length<=5 || startsWith("H") → true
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
        assertEquals(8000.0, stats.get("min"));
        assertEquals(35000.0, stats.get("max"));
        assertEquals(139000.0, stats.get("sum"));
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
