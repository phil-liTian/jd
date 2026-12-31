package com.jd.mallcoo.invoicecenter.common.config;

import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;
import org.springframework.core.convert.converter.Converter;

/**
 * @author : penghaiqing3
 * @date : 2023/7/28 12:02
 * @desc : 文件描述
 */
public class MyEnumToIntegerConverterFactory implements Converter<CommonEnum,Integer> {
    @Override
    public Integer convert(CommonEnum source) {
        return Integer.valueOf(source.getCode());
    }
}
