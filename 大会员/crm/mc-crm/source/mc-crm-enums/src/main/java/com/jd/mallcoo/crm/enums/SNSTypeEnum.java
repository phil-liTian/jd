package com.jd.mallcoo.crm.enums;

public enum SNSTypeEnum {
    /**
     * 未设置
     */
    NONE(0,""),
    /**
     *新浪微博|1
     */
    SINA(1,"新浪微博"),
    /**
     *腾讯微博|2
     */
    TENCENT(2,"腾讯微博"),
    /**
     * 微信号|3
     */
    WEI_XIN(3,"微信号"),
    /**
     *糯米|4
     */
    NUO_MI(4,"糯米"),
    /**
     *星河左邻右家用户|5
     */
    XHUSER(5,"星河左邻右家用户"),
    /**
     * 支付宝
     */
    ALI_PAY(6,"支付宝"),
    /**
     *新美大
     */
    MEI_TUAN(7,"新美大"),

    /**
     *微信小程序
     */
    WeChatMiniProgram(8,"微信小程序"),

    /**
     *天猫APP
     */
    TMall(9,"天猫APP"),

    /**
     *招商银行
     */
    CMB(10,"招商银行"),

    /**
     *云闪付
     */
    Yunshanfu(11,"云闪付"),

    /**
     *分销App
     */
    DistributionApp(12,"分销App"),

    /**
     *企业微信
     */
    EnterpriseWeChat(13,"企业微信"),

    /**
     *APP
     */
    APP(14,"APP"),

    ;

    SNSTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    public static SNSTypeEnum getEnum(int code) {
        for (SNSTypeEnum e : SNSTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }

    public String getDesc(int code) {
        for (SNSTypeEnum e : SNSTypeEnum.values()) {
            if (e.getCode() == code) {
                return e.getDesc();
            }
        }

        return "未知类型" + code;

    }
}
