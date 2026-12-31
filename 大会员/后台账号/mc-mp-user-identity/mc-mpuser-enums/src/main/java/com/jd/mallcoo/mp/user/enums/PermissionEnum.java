package com.jd.mallcoo.mp.user.enums;

/**
 * 权限枚举
 *
 * @author damon
 */
public enum PermissionEnum {


    // region
    /**
     * 无权限
     */
    SYS_NonePermission(1, "通用角色"),
    //endregion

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

    PermissionEnum(int code, String desc) {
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
