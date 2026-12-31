package com.jd.mallcoo.mp.user.enums;

/**
 * 角色变更动作枚举
 *
 * @Date: 2026/10/08
 */
public enum RoleVersionActionEnum {

    /**
     * 创建了角色
     */
    CREATE(1, "创建了角色"),

    /**
     * 编辑了角色
     */
    EDIT(2, "编辑了角色"),

    /**
     * 还原了角色
     */
    RESTORE(3, "还原了角色");

    /**
     * 枚举值
     */
    private final Integer code;

    /**
     * 动作描述
     */
    private final String desc;

    RoleVersionActionEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public Integer getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    /**
     * 根据枚举值获取枚举，非法值返回 null
     *
     * @param code 枚举值
     * @return
     */
    public static RoleVersionActionEnum getEnum(Integer code) {
        if (code == null) {
            return null;
        }

        for (RoleVersionActionEnum e : RoleVersionActionEnum.values()) {
            if (e.getCode().equals(code)) {
                return e;
            }
        }

        return null;
    }

    /**
     * 获取动作描述，非法值返回空字符串
     *
     * @param code 枚举值
     * @return
     */
    public static String getDesc(Integer code) {
        RoleVersionActionEnum action = getEnum(code);
        return action == null ? "" : action.getDesc();
    }
}
