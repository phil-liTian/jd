package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.test.model.Teacher;
import org.junit.Assert;
import org.junit.Test;

import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-09
 */
public class CustomTest {
    @Test
    public void equalA() {
        Long a = 0L;
        System.out.println(a.equals(0));
        System.out.println(a.equals(0L));

        Long b = 1L;
        System.out.println(b.equals(1));
        System.out.println(b.equals(1L));
        System.out.println(b.equals(0));
        System.out.println(b.equals(0L));
    }

    @Test
    public void firstToUpper() {
        String s = "listYes";
        String newString = firstToUpper(s);
        Assert.assertTrue(newString.equals("ListYes"));
    }

    private String firstToUpper(String s) {
        return s.substring(0, 1).toUpperCase() + s.substring(1, s.length());
    }

    @Test
    public void mathTest() {
        long a = 7;
        long b = 3;
        double c = (double) a / b;
        System.out.println(c);
        System.out.println(Math.ceil(c));

        long d = 15;
        long e = 16;
        long f = 10;
        System.out.println(Math.ceil((double) d / f));
        System.out.println(Math.ceil((double) e / f));
    }

    @Test
    public void testClazz() {
        List<String> list = new ArrayList<>();
        System.out.println(list instanceof List);
        System.out.println(list.getClass().isArray());
        Class<?> superclass = list.getClass().getSuperclass();
        System.out.println(superclass);
        Class<? extends List> s = list.getClass();
        System.out.println(s);
        LinkedList<String> list2 = new LinkedList<>();
        System.out.println(list2 instanceof List);
        System.out.println(list2.getClass());
        System.out.println(list2.getClass().getSuperclass());
    }

    @Test
    public void listTest() {
        List<Integer> list = new ArrayList<>();
        list.add(1);
        list.add(3);
        list.add(4);
        list.add(6);
        List<Integer> result1 = list.subList(0, 2);
        System.out.println(result1);
        List<Integer> result2 = list.subList(2, 4);
        System.out.println(result2);
    }

    @Test
    public void test2() {
        BigDecimal num1 = new BigDecimal(100);
        BigDecimal num2 = new BigDecimal(200);
        System.out.println(num1.compareTo(num2));
        System.out.println(num2.compareTo(num1));
    }

    @Test
    public void test3() {
        LocalDateTime localDateTime = LocalDateTime.now();
        LocalDate localDate = LocalDate.now();

        List<Teacher> list = new ArrayList<>();

        Teacher teacher1 = new Teacher();
        teacher1.setName("a");
        teacher1.setBirthday(localDate);
        teacher1.setCreateTime(localDateTime);
        teacher1.setUpdateTime(localDateTime);
        list.add(teacher1);

        Teacher teacher2 = new Teacher();
        teacher2.setName("a");
        teacher2.setBirthday(localDate);
        teacher2.setCreateTime(localDateTime);
        teacher2.setUpdateTime(localDateTime);
        list.add(teacher2);

        Teacher teacher3 = new Teacher();
        teacher3.setName("b");
        teacher3.setBirthday(localDate);
        teacher3.setCreateTime(localDateTime);
        teacher3.setUpdateTime(localDateTime);
        list.add(teacher3);
        ArrayList<Teacher> list1 = list.stream().collect(Collectors.collectingAndThen(Collectors.toCollection(() -> new TreeSet<>(Comparator.comparing(o -> o.getName() + ";" + o.getBirthday().toString()))), ArrayList::new));
        System.out.println(list1.size());
    }

    @Test
    public void test4() {
        Long a = 0L;
        System.out.println(a != 0);
        System.out.println(MessageFormat.format("a{0}b{1}c{2}", 1, 2, 3));
    }

    @Test
    public void test5(){
        Map<String,String> map = new HashMap<>();
        map.put("a", "1");
        map.put("a", "2");
        map.put("a", "3");
        map.put("b", "3");
        System.out.println(map.values());
    }

    @Test
    public void test6(){
        Teacher teacher = new Teacher();
        teacher.setName("cat");
        String name = teacher.getName();
        teacher.setName("dog");
        System.out.println(name);
        System.out.println();
    }
}
