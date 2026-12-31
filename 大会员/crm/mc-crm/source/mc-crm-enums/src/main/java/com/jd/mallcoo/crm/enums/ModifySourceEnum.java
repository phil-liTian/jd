package com.jd.mallcoo.crm.enums;

/**
 * 用户资料修改来源
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
public enum ModifySourceEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 后台
     */
    MP(1, "后台"),
    /**
     * 移动端
     */
    CLIENT(2, "移动端"),
    /**
     * 接口
     */
    API(3, "接口");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final ModifySourceEnum[] VALUES = ModifySourceEnum.values();

    ModifySourceEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ModifySourceEnum getEnum(int code) {
        for (ModifySourceEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
