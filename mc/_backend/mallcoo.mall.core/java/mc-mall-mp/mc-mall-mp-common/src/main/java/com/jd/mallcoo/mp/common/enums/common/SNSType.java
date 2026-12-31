package com.jd.mallcoo.mp.common.enums.common;

/**
 * SNS网站类别
 * 对应 .NET: Mc.Mall.Enum.SNSType
 */
public enum SNSType {
    /**
     * 新浪微博
     */
    Sina(1),

    /**
     * 腾讯微博
     */
    Tencent(2),

    /**
     * 微信号
     */
    WeiXin(3),

    /**
     * 糯米
     */
    NuoMi(4),

    /**
     * 星河左邻右家用户
     */
    XHUser(5),

    /**
     * 支付宝（口碑+天猫云mall）
     */
    AliPay(6),

    /**
     * 新美大
     */
    MeiTuan(7),

    /**
     * 微信小程序
     */
    WeChatMiniProgram(8),

    /**
     * 天猫APP
     */
    TMall(9),

    /**
     * 招商银行
     */
    CMB(10),

    /**
     * 云闪付
     */
    Yunshanfu(11),

    /**
     * 分销App
     */
    DistributionApp(12),

    /**
     * 企业微信
     */
    EnterpriseWeChat(13),

    /**
     * APP
     */
    APP(14),

    /**
     * 抖音
     */
    DouYin(15);

    private final int value;

    SNSType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static SNSType fromValue(int value) {
        for (SNSType type : values()) {
            if (type.value == value) {
                return type;
            }
        }
        return null;
    }
}
