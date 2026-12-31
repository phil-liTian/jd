package com.jd.mallcoo.mp.user.enums;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 11:14
 */
public enum CodeEnum {

    /**
     * 没有权限
     */
    PERMISSION_DENIED(-199, "没有权限"),

    /**
     * 异常
     */
    ERROR(-1, "异常"),

    /**
     * 成功
     */
    SUCCESS(1, "成功"),

    /**
     * 参数异常
     */
    PARAMS_ERROR(2, "参数异常"),

    /**
     * 请输入正确的手机号
     */
    USERPHONE_IS_ERROR(305, "请输入正确的手机号"),

    /**
     * 与绑定手机号不匹配
     */
    USERPHONE_NOT_MATCH(306, "与绑定手机号不匹配"),

    /**
     * 用户token错误或已过期
     */
    USER_TOKEN_ERROR(320, "用户token错误或已过期"),

    /**
     * 参数错误
     */
    PARAMETER_ERROR(5, "参数错误"),

    /**
     * 菜单XML配置不正确
     */
    MENU_XML_ERROR(6, "菜单XML配置不正确");


    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    CodeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static CodeEnum getEnum(int code) {
        for (CodeEnum e : CodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
