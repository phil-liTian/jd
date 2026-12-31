package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-05-18
 */
public enum SmsSendTypeEnum  implements CommonEnum {
    /**
     * 验证短信
     */
    VERIFY_SMS(0,"验证短信"),
    /**
     * 营销短信
     */
    MARKETING_SMS(1,"营销短信"),
    /**
     * 单发营销
     */
    SINGLE_MARKETING_SMS(2,"单发营销"),
    /**
     * 彩信短信
     */
    MMS_SMS(3,"彩信短信"),
    /**
     * 视频彩信
     */
    VIDEO_MMS_SMS(4,"视频彩信"),

    /**
     * 通知短信
     */
    NOTICE_SMS(5,"通知短信");
    private final int code;
    private final String desc;
    SmsSendTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
