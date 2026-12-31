package com.jd.mallcoo.tuan.common.utils;

import org.springframework.util.ReflectionUtils;

import java.util.List;

public class VersionUtil {

    public static <T> void updateVersion(T obj) {
        ReflectionUtils.doWithFields(obj.getClass(), field -> {
            if ("version".equals(field.getName())) {
                field.setAccessible(true);
                Integer version = (Integer) field.get(obj);
                if (version != null) {
                    field.set(obj, version + 1);
                }
            }
        });
    }

    public static <T> void updateVersion(List<T> list) {
        list.forEach(obj -> {
            ReflectionUtils.doWithFields(obj.getClass(), field -> {
                if ("version".equals(field.getName())) {
                    field.setAccessible(true);
                    Integer version = (Integer) field.get(obj);
                    if (version != null) {
                        field.set(obj, version + 1);
                    }
                }
            });
        });
    }
}
