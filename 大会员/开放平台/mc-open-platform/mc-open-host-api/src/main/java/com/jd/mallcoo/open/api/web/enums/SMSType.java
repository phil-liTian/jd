package com.jd.mallcoo.open.api.web.enums;

/**
 * 短信验证码类型
 *
 * @author converted from C#
 */
public enum SMSType {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    NONE(0, "无意义"),

    /**
     * 手机号码验证码
     */
    CHECK_PHONE_NUMBER(1, "手机号码验证码"),

    /**
     * 积分明细验证码
     */
    CHECK_SCORE_RECORD(2, "积分明细验证码");

    private final int code;
    private final String description;

    SMSType(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }

    public static SMSType fromCode(int code) {
        for (SMSType type : values()) {
            if (type.code == code) {
                return type;
            }
        }
        return NONE;
    }
}
