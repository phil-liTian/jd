package com.jd.mallcoo.sms.center.common.enums;

import java.util.EnumSet;

/**
 * 通用枚举接口，提供方法进行枚举转换。
 *
 * @author mallcoo
 */
public interface CommonEnum {
    /**
     * 获取枚举值
     *
     * @return
     */
    int getCode();

    /**
     * 获取枚举描述
     *
     * @return
     */
    String getDesc();


    /**
     * 通过枚举值获取枚举
     *
     * @param code  枚举值
     * @param clazz
     * @param <E>
     * @return
     */
    static <E extends Enum<E> & CommonEnum> E getEnum(int code, Class<E> clazz) {
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        E myEnum = allEnums.stream().filter(t -> t.getCode() == code).findFirst().orElseThrow();
        return myEnum;
    }

    static <E extends Enum<E> & CommonEnum> E getEnum(Integer code, Class<E> clazz) {
        if(code==null){
            return  null;
        }
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        E myEnum = allEnums.stream().filter(t -> t.getCode() == code).findFirst().orElseThrow();
        return myEnum;
    }
    /**
     * 获取EnumSet
     * @param clazz
     * @return
     * @param <E>
     */
    static <E extends Enum<E> & CommonEnum> EnumSet<E> getEnumSet(Class<E> clazz){
       return  EnumSet.allOf(clazz);
    }
}
