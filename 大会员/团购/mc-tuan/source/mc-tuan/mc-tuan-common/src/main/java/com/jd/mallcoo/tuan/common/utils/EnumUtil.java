package com.jd.mallcoo.tuan.common.utils;

import com.jd.mallcoo.tuan.common.enums.CommonEnum;

import java.util.HashMap;
import java.util.Map;

public class EnumUtil {
    private static final Map<Class<? extends CommonEnum>, Map<Integer, String>> ENUM_CACHE = new HashMap<>();

    public static <T extends CommonEnum> String getDesc(Integer code, Class<T> enumClass) {
        if (code == null){
            return "--";
        }
        Map<Integer, String> map = ENUM_CACHE.computeIfAbsent(enumClass, cls -> {
            Map<Integer, String> inner = new HashMap<>();
            for (CommonEnum e : cls.getEnumConstants()) {
                inner.put(e.getCode(), e.getDesc());
            }
            return inner;
        });
        return map.getOrDefault(code, "--");
    }

    private EnumUtil() {
    }
}
