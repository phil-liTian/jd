package com.jd.mallcoo.cardvoucher.entity.tools;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;

import java.lang.reflect.Field;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 实体转换辅助类
 *
 * @param <T> 目标类型
 */
public class ModelConvertHelper<T> {

//    /**
//     * DataTable转List
//     *
//     * @param dataTable 数据表
//     * @return 对象列表
//     */
//    @SuppressWarnings("unchecked")
//    public static <T> List<T> convertToModel(java.sql.ResultSet dataTable, Class<T> clazz) throws Exception {
//        // 定义集合
//        List<T> resultList = new ArrayList<>();
//
//        // 获得此模型的类型
//        // 获得此模型的公共属性
//        Field[] fields = clazz.getDeclaredFields();
//
//        while (dataTable.next()) {
//            T instance = clazz.getDeclaredConstructor().newInstance();
//            for (Field field : fields) {
//                String fieldName = field.getName();
//                // 检查DataTable是否包含此列
//                try {
//                    Object value = dataTable.getObject(fieldName);
//                    if (value != null) {
//                        // 设置可访问
//                        field.setAccessible(true);
//                        String typeName = field.getType().getName();
//                        switch (typeName) {
//                            case "long":
//                            case "java.lang.Long":
//                                field.set(instance, ((Number) value).longValue());
//                                break;
//                            case "int":
//                            case "java.lang.Integer":
//                                field.set(instance, ((Number) value).intValue());
//                                break;
//                            case "short":
//                            case "java.lang.Short":
//                                field.set(instance, ((Number) value).shortValue());
//                                break;
//                            case "boolean":
//                            case "java.lang.Boolean":
//                                field.set(instance, Boolean.parseBoolean(value.toString()));
//                                break;
//                            default:
//                                field.set(instance, value);
//                                break;
//                        }
//                    }
//                } catch (Exception ignored) {
//                    // 列不存在或无法设置值时跳过
//                }
//            }
//            resultList.add(instance);
//        }
//
//        return resultList;
//    }

    /**
     * DataTable转List
     *
     * @param dt DataTable
     * @return 对象列表
     */
    public static <T> List<T> convertToModel(List<Map<String, Object>> dt, Class<T> clazz) throws Exception {
        // 定义集合
        List<T> ts = new ArrayList<>();

        // 获得此模型的类型
        // 获得此模型的公共属性
        Field[] propertys = clazz.getDeclaredFields();
        String tempName = "";

        for (Map<String, Object> dr : dt) {
            T t = clazz.getDeclaredConstructor().newInstance();
            for (Field pi : propertys) {
                tempName = pi.getName(); // 检查DataTable是否包含此列
                
                // 判断此属性是否有Setter
                try {
                    pi.setAccessible(true);
                } catch (Exception e) {
                    continue;
                }

                try {
                    if (dr.containsKey(tempName)) {
                        Object value = dr.get(tempName);
                        if (value != null) {
                            switch (pi.getType().getName()) {
                                case "long":
                                case "java.lang.Long":
                                    pi.set(t, ((Number) value).longValue());
                                    break;
                                case "int":
                                case "java.lang.Integer":
                                    pi.set(t, ((Number) value).intValue());
                                    break;
                                case "short":
                                case "java.lang.Short":
                                    pi.set(t, ((Number) value).shortValue());
                                    break;
                                case "boolean":
                                case "java.lang.Boolean":
                                    pi.set(t, Boolean.parseBoolean(value.toString()));
                                    break;
                                default:
                                    pi.set(t, value);
                                    break;
                            }
                        }
                    }
                } catch (Exception ignored) {
                    // 列不存在或无法设置值时跳过
                }
            }
            ts.add(t);
        }
        return ts;
    }

    /**
     * List<Map>转List (使用Jackson)
     *
     * @param list Map列表
     * @param typeReference 类型引用
     * @return 对象列表
     */
    public static <T> List<T> convertToModel(List<Map<String, Object>> list, TypeReference<List<T>> typeReference) throws Exception {
        ObjectMapper objectMapper = new com.fasterxml.jackson.databind.ObjectMapper();
        return objectMapper.readValue(objectMapper.writeValueAsString(list), typeReference);
    }

    /**
     * List<Map>转List (使用Fastjson)
     *
     * @param list Map列表
     * @param typeReference 类型引用
     * @return 对象列表
     */
    public static <T> List<T> convertToModel(List<Map<String, String>> list, com.alibaba.fastjson.TypeReference<List<T>> typeReference) throws Exception {
        String json = com.alibaba.fastjson.JSON.toJSONString(list);
        return com.alibaba.fastjson.JSON.parseObject(json, typeReference);
    }

    /**
     * JSON字符串转List
     *
     * @param json JSON字符串
     * @param typeReference 类型引用
     * @return 对象列表
     */
    public static <T> List<T> ConvertToModel(String json, com.fasterxml.jackson.core.type.TypeReference<List<T>> typeReference) throws Exception {
        com.fasterxml.jackson.databind.ObjectMapper objectMapper = new com.fasterxml.jackson.databind.ObjectMapper();
        return objectMapper.readValue(json, typeReference);
    }

    /**
     * JSON字符串转List (使用Fastjson)
     *
     * @param json JSON字符串
     * @param typeReference 类型引用
     * @return 对象列表
     */
    public static <T> List<T> ConvertToModelFastjson(String json, com.alibaba.fastjson.TypeReference<List<T>> typeReference) throws Exception {
        return com.alibaba.fastjson.JSON.parseObject(json, typeReference);
    }
}