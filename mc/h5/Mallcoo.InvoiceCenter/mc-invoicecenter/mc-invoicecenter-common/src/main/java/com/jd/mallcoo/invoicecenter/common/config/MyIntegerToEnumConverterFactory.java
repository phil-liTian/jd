package com.jd.mallcoo.invoicecenter.common.config;

import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;
import org.springframework.core.convert.converter.Converter;
import org.springframework.core.convert.converter.ConverterFactory;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 12:02
 * @desc : 文件描述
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
