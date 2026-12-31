package com.jd.mallcoo.cardvoucher.mp.website.util;

import jakarta.servlet.http.HttpServletRequest;
import org.apache.commons.lang3.StringUtils;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;

/**
 * 请求参数绑定工具类
 * 用于将 request 中的参数绑定到对象中
 */
public class RequestParamBinder {

    /**
     * 将 request 中的参数绑定到目标对象
     * @param request HTTP请求对象
     * @param target 目标对象
     * @param prefix 参数名前缀
     */
    public static void bind(HttpServletRequest request, Object target, String prefix) {
        if (request == null || target == null || StringUtils.isBlank(prefix)) {
            return;
        }

        Class<?> clazz = target.getClass();
        Field[] fields = clazz.getDeclaredFields();

        for (Field field : fields) {
            String fieldName = field.getName();
            String paramName = prefix + "." + fieldName;

            String paramValue = request.getParameter(paramName);

            if (StringUtils.isNotBlank(paramValue)) {
                try {
                    Object value = convertValue(paramValue, field.getType());
                    String setterName = "set" + capitalize(fieldName);
                    Method setter = clazz.getMethod(setterName, field.getType());
                    setter.invoke(target, value);
                } catch (Exception e) {
                    // 忽略绑定失败的参数
                    System.err.println("Failed to bind parameter: " + paramName + ", value: " + paramValue);
                    e.printStackTrace();
                }
            }
        }
    }

    /**
     * 将字符串值转换为目标类型
     */
    private static Object convertValue(String value, Class<?> targetType) {
        if (value == null || value.isEmpty()) {
            return null;
        }

        try {
            if (targetType == String.class) {
                return value;
            } else if (targetType == Integer.class || targetType == int.class) {
                return Integer.parseInt(value);
            } else if (targetType == Long.class || targetType == long.class) {
                return Long.parseLong(value);
            } else if (targetType == Double.class || targetType == double.class) {
                return Double.parseDouble(value);
            } else if (targetType == Float.class || targetType == float.class) {
                return Float.parseFloat(value);
            } else if (targetType == Boolean.class || targetType == boolean.class) {
                return Boolean.parseBoolean(value);
            } else if (targetType == Short.class || targetType == short.class) {
                return Short.parseShort(value);
            } else if (targetType == Byte.class || targetType == byte.class) {
                return Byte.parseByte(value);
            } else if (targetType == LocalDateTime.class) {
                return parseLocalDateTime(value);
            } else if (targetType == LocalDate.class) {
                return LocalDate.parse(value, DateTimeFormatter.ISO_LOCAL_DATE);
            } else if (targetType == LocalTime.class) {
                return LocalTime.parse(value, DateTimeFormatter.ISO_LOCAL_TIME);
            }
        } catch (Exception e) {
            System.err.println("Failed to convert value: " + value + " to type: " + targetType);
            e.printStackTrace();
            return null;
        }

        return null;
    }

    /**
     * 解析 LocalDateTime 字符串
     * 支持多种格式
     */
    private static LocalDateTime parseLocalDateTime(String value) {
        if (value == null || value.isEmpty()) {
            return null;
        }

        // 尝试常见的日期时间格式
        String[] patterns = {
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd'T'HH:mm:ss",
            "yyyy-MM-dd HH:mm:ss.SSS",
            "yyyy-MM-dd'T'HH:mm:ss.SSS",
            "yyyy/MM/dd HH:mm:ss",
            "yyyy-MM-dd"
        };

        for (String pattern : patterns) {
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern(pattern);
                return LocalDateTime.parse(value, formatter);
            } catch (Exception e) {
                // 继续尝试下一个格式
            }
        }

        // 尝试 ISO 格式
        try {
            return LocalDateTime.parse(value);
        } catch (Exception e) {
            throw new IllegalArgumentException("无法解析日期时间: " + value);
        }
    }

    /**
     * 首字母大写
     */
    private static String capitalize(String str) {
        if (str == null || str.isEmpty()) {
            return str;
        }
        return str.substring(0, 1).toUpperCase() + str.substring(1);
    }
}