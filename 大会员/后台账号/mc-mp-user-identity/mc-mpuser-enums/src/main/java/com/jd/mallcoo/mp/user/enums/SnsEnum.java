package com.jd.mallcoo.mp.user.enums;

/**
 * SNS网站类别
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 16:58
 */
public enum SnsEnum {

    /**
     * 新浪微博
     */
    SINA(1, "新浪微博"),

    /**
     * 腾讯微博
     */
    TENCENT(2, "腾讯微博"),

    /**
     * 腾讯微博
     */
    WEIXIN(3, "微信号"),

    /**
     * 糯米
     */
    NUOMI(4, "糯米"),

    /**
     * 星河左邻右家用户
     */
    XHUSER(5, "星河左邻右家用户"),

    /**
     * 支付宝
     */
    ALIPAY(6, "支付宝"),

    /**
     * 新美大
     */
    MEITUAN(7, "新美大"),

    /**
     * 微信小程序
     */
    WECHAT_MINI_PROGRAM(8, "微信小程序"),

    /**
     * 天猫
     */
    TMALL(9, "天猫");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    SnsEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static SnsEnum getEnum(int code) {
        for (SnsEnum e : SnsEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
