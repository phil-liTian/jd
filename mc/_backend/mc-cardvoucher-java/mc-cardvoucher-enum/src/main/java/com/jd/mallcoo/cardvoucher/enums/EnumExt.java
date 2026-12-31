package com.jd.mallcoo.cardvoucher.enums;

/**
 * 枚举扩展工具类
 * 提供枚举相关的辅助方法
 */
public final class EnumExt {

    /**
     * 获取枚举的描述
     * 如果枚举实现了 CommonEnum 接口，则返回其描述
     * 否则返回枚举的名称
     *
     * @param value 枚举值
     * @return 枚举描述
     * @throws IllegalArgumentException 如果枚举值为 null
     */
    public static String getDescription(Enum<?> value) {
        if (value == null) {
            throw new IllegalArgumentException("value cannot be null");
        }

        if (value instanceof com.jd.mallcoo.cardvoucher.enums.CommonEnum) {
            String desc = ((com.jd.mallcoo.cardvoucher.enums.CommonEnum) value).getDesc();
            // 如果描述为空，返回枚举名称
            return desc != null && !desc.isEmpty() ? desc : value.name();
        }

        // 如果没有实现 CommonEnum，返回枚举名称
        return value.name();
    }

    /**
     * 获取枚举的整数代码
     * 如果枚举实现了 CommonEnum 接口，则返回其代码
     * 否则返回枚举的 ordinal 值
     *
     * @param value 枚举值
     * @return 枚举代码
     * @throws IllegalArgumentException 如果枚举值为 null
     */
    public static int getCode(Enum<?> value) {
        if (value == null) {
            throw new IllegalArgumentException("value cannot be null");
        }

        if (value instanceof com.jd.mallcoo.cardvoucher.enums.CommonEnum) {
            return ((com.jd.mallcoo.cardvoucher.enums.CommonEnum) value).getCode();
        }

        // 如果没有实现 CommonEnum，返回 ordinal
        return value.ordinal();
    }

    private EnumExt() {
        // 工具类，禁止实例化
    }
}
