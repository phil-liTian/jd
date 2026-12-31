package com.jd.mallcoo.mp.user.enums;

/**
 * 角色枚举
 *
 * @author damon
 * @date 2020-08-12
 */
public enum RoleTypeEnum {

    /**
     * 通用角色
     */
    CURRENCY(1, "通用角色"),

    /**
     * 集团角色
     */
    MALL_GROUP(2, "集团角色"),

    /**
     * 商场角色
     */
    MALL(3, "商场角色");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    RoleTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static RoleTypeEnum getEnum(int code) {
        for (RoleTypeEnum e : RoleTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
