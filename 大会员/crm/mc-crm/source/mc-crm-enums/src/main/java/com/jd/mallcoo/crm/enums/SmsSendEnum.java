package com.jd.mallcoo.crm.enums;

/**
 * 短信发送渠道的短信类型枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-24
 */
public enum SmsSendEnum {

    /**
     * 验证码
     */
    CHECK_CODE(0, "验证码"),
    /**
     * 一般内容
     */
    CONTENT(1, "一般内容"),
    /**
     * 语音
     */
    VOICE(2, "语音"),
    /**
     * ContentLog
     */
    CONTENT_LOG(3, "ContentLog");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    SmsSendEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static SmsSendEnum getEnum(int code) {
        for (SmsSendEnum e : SmsSendEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
