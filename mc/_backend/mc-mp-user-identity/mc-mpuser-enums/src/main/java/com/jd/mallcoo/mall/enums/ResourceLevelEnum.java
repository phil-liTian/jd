package com.jd.mallcoo.mall.enums;

import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;

/**
 * 资源层级枚举（集团、子集团、商场）
 *
 * @author damon
 * @date 2020-08-17
 */
public enum ResourceLevelEnum {

    /**
     * 集团
     */
    GROUP(1, "集团"),

    /**
     * 子集团
     */
    SUB_GROUP(2, "子集团"),

    /**
     * 商场
     */
    MALL(3, "商场"),

    /**
     * 商户
     */
    SHOP(4, "商户");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    ResourceLevelEnum(Integer code, String desc) {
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
