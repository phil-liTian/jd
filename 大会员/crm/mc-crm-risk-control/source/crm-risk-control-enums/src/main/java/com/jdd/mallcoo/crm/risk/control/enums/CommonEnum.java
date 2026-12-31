package com.jdd.mallcoo.crm.risk.control.enums;

import java.util.EnumSet;
import java.util.Objects;

/**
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
