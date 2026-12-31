package com.jd.mallcoo.crm.enums;

public enum ExternalSystemTypeEnum {

    /**
     * 猫酷BI系统
     */
    MallCooBiSystem(1,"猫酷BI系统"),
    /// <summary>
    /// 猫酷IMS规则
    /// </summary>
    MallICooMS (2,"猫酷IMS规则");
    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final BizStatusEnum[] VALUES = BizStatusEnum.values();

    ExternalSystemTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static BizStatusEnum getEnum(int code) {
        for (BizStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
