package com.jd.mallcoo.crm.enums;

/**
 * 数据状态枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-08-24
 */
public enum BizStatusEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 正常
     */
    NORMAL(1, "正常"),
    /**
     * 已冻结
     */
    FREEZED(2, "已冻结"),
    /**
     * 已删除
     */
    DELETED(3, "已删除");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    BizStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    private static final BizStatusEnum[] VALUES = BizStatusEnum.values();

    public static BizStatusEnum getEnum(int code) {
        for (BizStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
