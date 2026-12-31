package com.jd.mallcoo.track.common.enumConverter.factory;

import com.jd.mallcoo.track.common.enumConverter.BaseEnum;
import com.jd.mallcoo.track.common.enumConverter.StringNameToEnumConverter;
import org.springframework.core.convert.converter.Converter;
import org.springframework.core.convert.converter.ConverterFactory;

import java.util.HashMap;
import java.util.Map;

/**
 * 字符串名称到枚举的转换器工厂，实现 Spring 的 ConverterFactory 接口。
 * <p>用于创建和管理字符串名称到枚举的转换器实例。</p>
 */
public class StringNameToEnumConverterFactory implements ConverterFactory<String, BaseEnum> {

    /**
     * 转换器缓存，按目标类型存储
     */
    private static final Map<Class, Converter> CONVERTERS = new HashMap<>();

    /**
     * 获取指定目标类型的转换器
     *
     * @param targetType 目标枚举类型
     * @return 对应的转换器实例
     */
    @Override
    public <T extends BaseEnum> Converter<String, T> getConverter(Class<T> targetType) {
        Converter<String, T> converter = CONVERTERS.get(targetType);
        if (converter == null) {
            converter = new StringNameToEnumConverter<>(targetType);
            CONVERTERS.put(targetType, converter);
        }
        return converter;
    }
}
