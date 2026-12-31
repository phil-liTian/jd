package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author liuxiaoqing45
 * @date 2024-01-17
 */
public enum AttachmentType implements CommonEnum {

    /**
     * 纯文本
     */
    TEXT(0, "纯文本"),
    /**
     * 视频
     */
    VIDEO(1, "视频"),
    /**
     * 语音
     */
    AUDIO(2, "语音"),
    /**
     * 图片
     */
    IMAGE(3, "图片");
    private final int code;
    private final String desc;

    AttachmentType(int code, String desc) {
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
