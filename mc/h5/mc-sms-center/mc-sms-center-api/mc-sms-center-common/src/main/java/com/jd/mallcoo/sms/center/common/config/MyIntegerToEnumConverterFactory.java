package com.jd.mallcoo.sms.center.common.config;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import org.springframework.core.convert.converter.Converter;
import org.springframework.core.convert.converter.ConverterFactory;

/**
 * @author lxq
 * @date 2023-05-23
 */
public class MyIntegerToEnumConverterFactory  implements ConverterFactory<Integer, CommonEnum> {
    @Override
    public <T extends CommonEnum> Converter<Integer, T> getConverter(Class<T> targetType) {
        return source ->  {
            for (T t : targetType.getEnumConstants()) {
                if (source.equals(t.getCode())) {
                    return t;
                }
            }
            return null;
        };
    }
}
