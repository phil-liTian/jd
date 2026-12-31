package com.jd.mallcoo.track.common.enumConverter;

import org.apache.commons.lang3.ObjectUtils;
import org.springframework.core.convert.converter.Converter;

import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 整数到枚举的转换器，实现 Spring 的 Converter 接口。
 * <p>支持将整数类型的枚举编码转换为对应的枚举实例。</p>
 */
public class IntegerToEnumConverter<T extends BaseEnum> implements Converter<Integer, T> {

    /**
     * 枚举映射缓存，按枚举类型名称分组存储
     */
    private static ConcurrentHashMap<String, Map<Integer, Object>> enumMaps = new ConcurrentHashMap<>();

    /**
     * 枚举类型名称
     */
    private String typeName;

    /**
     * 构造函数
     *
     * @param enumType 枚举类型
     */
    public IntegerToEnumConverter(Class<T> enumType) {
        var key = enumType.getTypeName();
        if (!enumMaps.containsKey(key)) {
            Map<Integer, Object> enumMap = new HashMap<>();
            T[] enums = enumType.getEnumConstants();
            for (T e : enums) {
                enumMap.put(e.getCode(), e);
            }
            enumMaps.put(key, enumMap);
        }
        this.typeName = key;
    }

    /**
     * 将整数转换为对应的枚举实例
     *
     * @param source 整数类型的枚举编码
     * @return 对应的枚举实例，未找到时抛出异常
     * @throws IllegalArgumentException 无法匹配对应的枚举类型时抛出
     */
    @Override
    public T convert(Integer source) {
        if (source == null) {
            return null;
        }
        var enumMap = enumMaps.get(typeName);
        T t = (T) enumMap.get(source);
        if (ObjectUtils.isEmpty(t)) {
            throw new IllegalArgumentException("无法匹配对应的枚举类型");
        }
        return t;
    }
}