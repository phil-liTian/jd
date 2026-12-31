package com.jd.mallcoo.crm.enums;

import java.util.EnumSet;
import java.util.Objects;

/**
 * 基础枚举接口，其他枚举类继续该接口，实现通过int获取枚举的方法。
 *
 * @author yuanchengman
 * @date 2021-01-11
 */
public interface CommonEnum {

    int getCode();

    String getDesc();

    static <E extends Enum<E> & CommonEnum> E getEnum(Integer code, Class<E> clazz) {
        Objects.requireNonNull(code);
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        E myEnum = allEnums.stream().filter(t -> t.getCode() == code).findFirst().orElseThrow();
        return myEnum;
    }

    static <E extends Enum<E> & CommonEnum> E getEnum(int code, Class<E> clazz) {
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        E myEnum = allEnums.stream().filter(t -> t.getCode() == code).findFirst().orElseThrow();
        return myEnum;
    }
}
