package com.jd.mallcoo.cardvoucher.coupon.clientcode;


import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 枚举扩展工具类
 */
public class EnumUtil {

    private EnumUtil() {
        // 工具类，禁止实例化
    }

    /**
     * 获取枚举的描述信息
     *
     * @param enumValue 枚举值
     * @return 枚举描述，如果枚举值为null则抛出异常，如果没有描述则返回枚举名称
     */
    public static String getDesc(Enum<?> enumValue) {
        if (enumValue == null) {
            throw new IllegalArgumentException("enumValue cannot be null");
        }

        // 如果实现了 CommonEnum 接口，直接调用 getDesc()
        if (enumValue instanceof CommonEnum) {
            String desc = ((CommonEnum) enumValue).getDesc();
            return desc != null ? desc : enumValue.name();
        }

        // 默认返回枚举名称
        return enumValue.name();
    }

    /**
     * 根据code获取实现了CommonEnum接口的枚举
     *
     * @param code       枚举code
     * @param enumClass  枚举类
     * @param <T>        枚举类型
     * @return 枚举实例，如果找不到则返回null
     */
    public static <T extends Enum<T> & CommonEnum> T getEnum(int code, Class<T> enumClass) {
        for (T e : enumClass.getEnumConstants()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return null;
    }

    /**
     * 获取枚举的code值
     *
     * @param enumValue 枚举值
     * @return code值，如果不是CommonEnum则返回ordinal()
     */
    public static int getCode(Enum<?> enumValue) {
        if (enumValue == null) {
            throw new IllegalArgumentException("enumValue cannot be null");
        }

        if (enumValue instanceof CommonEnum) {
            return ((CommonEnum) enumValue).getCode();
        }

        return enumValue.ordinal();
    }
}
