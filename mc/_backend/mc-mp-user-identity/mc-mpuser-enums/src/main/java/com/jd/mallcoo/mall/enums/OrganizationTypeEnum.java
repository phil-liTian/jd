package com.jd.mallcoo.mall.enums;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/27 19:21
 */
public enum OrganizationTypeEnum {

    /**
     * 集团
     */
    GROUP(1, "集团"),

    /**
     * 项目组
     */
    SUB_GROUP(2, "项目组"),

    /**
     * 商场
     */
    MALL(3, "商场");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    OrganizationTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ResourceLevelEnum getEnum(int code) {
        for (ResourceLevelEnum e : ResourceLevelEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
