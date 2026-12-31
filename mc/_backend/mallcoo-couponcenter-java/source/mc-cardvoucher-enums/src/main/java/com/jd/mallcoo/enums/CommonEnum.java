package com.jd.mallcoo.enums;

import java.util.EnumSet;
import java.util.Optional;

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
        Optional<E> myEnumOptional = allEnums.stream().filter(t -> t.getCode() == code).findFirst();
        if(myEnumOptional.isPresent()){
            return myEnumOptional.get();
        }
        //如果没找到对应枚举，则表示为“None(0)”枚举
        return allEnums.stream().filter(t -> t.getCode() == 0).findFirst().orElseThrow();
    }

    /**
     * 校验指定int值是否在指定枚举中
     *
     * @param code  枚举值
     * @param clazz 枚举类
     * @param <E>   枚举类型
     * @return true表示存在，false表示不存在
     */
    static <E extends Enum<E> & CommonEnum> boolean isValidEnum(int code, Class<E> clazz) {
        EnumSet<E> allEnums = EnumSet.allOf(clazz);
        return allEnums.stream().anyMatch(t -> t.getCode() == code);
    }
}
