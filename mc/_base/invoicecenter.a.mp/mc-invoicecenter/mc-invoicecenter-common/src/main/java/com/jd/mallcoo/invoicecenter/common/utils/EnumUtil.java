package com.jd.mallcoo.invoicecenter.common.utils;

import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;

import java.util.Arrays;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 17:12
 * @desc : 文件描述
 */
public class EnumUtil {
    public static <T extends CommonEnum> T getEnum(int code,Class<T> clazz){
        try {
            return Arrays.stream(clazz.getEnumConstants()).filter(e->e.getCode() == code)
                    .findFirst().get();
        }
        catch(Exception e) {
            return null;
        }
    }
}
