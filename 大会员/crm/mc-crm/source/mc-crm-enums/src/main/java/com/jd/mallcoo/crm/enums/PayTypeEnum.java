package com.jd.mallcoo.crm.enums;

/**
 * 支付方式枚举
 *
 * @author yuanchengman
 * @date 2021-04-01
 */
public enum PayTypeEnum implements CommonEnum {
    /**
     * 未知
     */
    NONE(0, "未知"),
    /**
     * 现金
     */
    CASH(1, "现金"),
    /**
     * 支付宝
     */
    ALIPAY(2, "支付宝"),
    /**
     * 微信
     */
    WEIXIN(3, "微信"),
    /**
     * 银行卡
     */
    BANK_CARD(4, "银行卡"),
    /**
     * 平安付
     */
    PAPAY(5, "平安付"),
    /**
     * 点评
     */
    MEITUAN(6, "点评"),
    /**
     * 其他
     */
    OTHER(7, "其他"),
    /**
     * QQ钱包
     */
    QQPAY(8, "QQ钱包"),
    /**
     * 银联云支付
     */
    UNIONPAY(9, "银联云支付"),
    /**
     * 支票
     */
    CHECK(10, "支票"),
    /**
     * 储值卡
     */
    STORED_CARD(11, "储值卡"),
    /**
     * 优惠券
     */
    COUPON(12, "优惠券"),

    /**
     * 白条
     */
    BaiTiao(13, "白条"),


    /**
     * 云闪付支付
     */
    Yunshanfu(14, "云闪付支付"),


    /**
     * 数字人民币
     */
    DCEP(15, "数字人民币"),

    /**
     * Visa卡
     */
    Visa(16, "Visa卡"),

    /**
     * 万事达卡
     */
    Master(17, "万事达卡"),

    /**
     * 运通卡
     */
    Ammer(18, "运通卡")
    ;

    PayTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private final int code;
    private final String desc;

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    private static final PayTypeEnum[] VALUES = PayTypeEnum.values();

    public static PayTypeEnum getEnum(int code) {
        for (PayTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
