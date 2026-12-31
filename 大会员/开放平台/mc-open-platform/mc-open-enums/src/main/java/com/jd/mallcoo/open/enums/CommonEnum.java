package com.jd.mallcoo.open.enums;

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

    /**
     * 据枚举的常量字段名称来获取对应枚举
     * @param str
     * @param clazz
     * @return
     * @param <E>
     */
    static <E extends Enum<E> & CommonEnum> E getEnum(String str, Class<E> clazz) {
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        return allEnums.stream().filter(t -> t.name().equalsIgnoreCase(str)).findFirst().orElseThrow();
    }

    static <E extends Enum<E> & CommonEnum> String getDesc(Integer code, Class<E> clazz) {
        if (code == null) {
            return "--";
        }
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        return allEnums.stream()
                .filter(item -> item.getCode() == code)
                .findFirst()
                .map(E::getDesc)
                .orElse("--");
    }
}
