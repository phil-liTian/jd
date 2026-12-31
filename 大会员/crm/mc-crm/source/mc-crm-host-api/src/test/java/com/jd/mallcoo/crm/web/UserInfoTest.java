package com.jd.mallcoo.crm.web;

import com.fasterxml.jackson.core.JsonProcessingException;
import org.apache.commons.lang3.StringUtils;
import org.junit.Test;

import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Objects;

import static org.junit.Assert.assertTrue;

public class UserInfoTest {
    @Test
    public void test1() throws JsonProcessingException {
//        UserInfo userInfo = new UserInfo();
//        ObjectMapper objectMapper = new ObjectMapper();
//        Map<String, Object> map = new LinkedHashMap<>(32);
//        ReflectionUtils.doWithFields(userInfo.getClass(), field -> {
//            ReflectionUtils.makeAccessible(field);
//            // 如果字段添加了我们自定义的AutoIncKey注解
//            if (field.isAnnotationPresent(TableField.class)) {
//                TableField annotation = field.getAnnotation(TableField.class);
//                Class1 entity = new Class1();
//                entity.columnName = annotation.value();
//                entity.fieldName = field.getName();
//                if (field.getType().equals(Long.class)) {
//                    entity.defaultValue = 0;
//                } else if (field.getType().equals(Integer.class)) {
//                    entity.defaultValue = 0;
//                } else if (field.getType().equals(Integer.class)) {
//                    entity.defaultValue = 0;
//                } else if (field.getType().equals(String.class)) {
//                    entity.defaultValue = "";
//                } else if (field.getType().equals(LocalDate.class)) {
//                    entity.defaultValue = "1900-01-01";
//                } else if (field.getType().equals(LocalDateTime.class)) {
//                    entity.defaultValue = "1900-01-01'T'00:00:00.000Z";
//                } else if (field.getType().equals(Date.class)) {
//                    entity.defaultValue = "1900-01-01'T'00:00:00.000Z";
//                }
//                map.put(field.getName(), entity.defaultValue);
//            }
//        });
////        String str = objectMapper.writeValueAsString(list);
////        JSON.parseObject(str);
//        String strJson = objectMapper.writeValueAsString(map);
//        UserInfo obj1 = new UserInfo();
//        String str = objectMapper.writeValueAsString(obj1);
//        LinkedHashMap<String, Object> jsonMap = JSON.parseObject(str, new TypeReference<LinkedHashMap<String, Object>>() {
//        });
//        System.out.println(jsonMap.size());

//        String str = DigestUtils.md5Hex("123456").toUpperCase();
//        System.out.println(str);
//        Map<String, String> map = new LinkedHashMap<>();
//        map.put("a", "a");
//        map.put("1", "1");
//        map.put("5", "5");
//        map.put("3", "3");
//        map.put("b", "b");
//
//        for (Map.Entry<String, String> entry : map.entrySet()) {
//            System.out.println(entry.getKey() + ":" + entry.getValue());
//        }
//
//        System.out.println(StringUtils.removeEnd("www.baidu.com", "/"));
    }
}
