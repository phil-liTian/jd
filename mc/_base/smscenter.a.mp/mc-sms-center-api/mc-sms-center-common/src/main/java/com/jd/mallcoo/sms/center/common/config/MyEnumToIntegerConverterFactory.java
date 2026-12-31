package com.jd.mallcoo.sms.center.common.config;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import org.springframework.core.convert.converter.Converter;

/**
 * @author lxq
 * @date 2023-05-30
 */
public class MyEnumToIntegerConverterFactory implements Converter<CommonEnum,Integer> {
    @Override
    public Integer convert(CommonEnum source) {
        return Integer.valueOf(source.getCode());
    }
}
