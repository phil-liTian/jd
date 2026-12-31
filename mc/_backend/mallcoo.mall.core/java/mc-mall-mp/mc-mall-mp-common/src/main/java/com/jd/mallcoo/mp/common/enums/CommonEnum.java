package com.jd.mallcoo.mp.common.enums;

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
     * 获取枚举值（与 getCode() 相同，用于兼容）
     *
     * @return
     */
    default int getValue() {
        return getCode();
    }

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
        E myEnum = allEnums.stream().filter(t -> t.getCode() == code).findFirst().orElse(null);
        return myEnum;
    }

    static <E extends Enum<E> & CommonEnum> E getEnumByDesc(String desc, Class<E> clazz) {
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        E myEnum = allEnums.stream().filter(t -> t.getDesc().equals(desc)).findFirst().orElse(null);
        return myEnum;
    }
}
