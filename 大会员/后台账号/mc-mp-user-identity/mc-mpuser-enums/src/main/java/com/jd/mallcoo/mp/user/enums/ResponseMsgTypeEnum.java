package com.jd.mallcoo.mp.user.enums;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:47
 */
public enum ResponseMsgTypeEnum {
    /**
     * 文本
     */
    TEXT(0, "文本"),
    /**
     * 图文（点击跳转到外链）
     */
    NEWS(1, "图文（点击跳转到外链）"),
    /**
     * 音乐
     */
    MUSIC(2, "音乐"),
    /**
     * 图片
     */
    IMAGE(3, "图片"),
    /**
     * 语音
     */
    VOICE(4, "语音"),
    /**
     * 视频
     */
    VIDEO(5, "视频"),
    /**
     * 多客服
     */
    TRANSFER_CUSTOMER_SERVICE(6, "多客服"),
    /**
     * 小程序卡片
     */
    MINI_PROGRAM_PAGE(7, "小程序卡片"),
    /**
     *  多图文（公众号内的图文，有对应的MEDIAID）
     */
    MULTIPLE_NEWS(106, "多图文（公众号内的图文，有对应的MEDIAID）"),
    /**
     *  位置
     */
    LOCATION_MESSAGE(107, "位置"),
    /**
     *  无回复
     */
    NO_RESPONSE(110, "无回复");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    ResponseMsgTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ResponseMsgTypeEnum getEnum(int code) {
        for (ResponseMsgTypeEnum e : ResponseMsgTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
