package com.jd.mallcoo.open.api.web.enums;

/**
 * 短信发送类型
 */
public enum SmsSendType {
    /**
     * 验证码
     */
    CHECK_CODE(0, "验证码"),

    /**
     * 内容短信
     */
    CONTENT(1, "内容短信"),

    /**
     * 语音
     */
    VOICE(2, "语音"),

    /**
     * 内容日志
     */
    CONTENT_LOG(3, "内容日志");

    private final int code;
    private final String description;

    SmsSendType(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }

    public static SmsSendType fromCode(int code) {
        for (SmsSendType type : values()) {
            if (type.code == code) {
                return type;
            }
        }
        return CHECK_CODE;
    }
}
