package com.jd.mallcoo.crm.enums;

/**
 * @Author: zzc
 * @Date: 2020/9/16 17:05
 */
public enum ReturnChannelTypeEnum {
    /**
     *后台
     */
    BACKSTAGE(1, "后台"),
    /**
     *开放接口
     */
    OPEN_INTERFACE(2, "开放接口"),
    /**
     *支付宝口碑
     */
    ALI_PAY(3, "支付宝口碑"),
    /**
     *积分商城
     */
    BONUS_MALL(4, "积分商城"),
    /**
     *天猫云Mall
     */
    T_MALL_CLOUD_MALL(5, "天猫云Mall"),
    /**
     * 请填写完整信息
     */
    WEI_XIN_MALL(6, "微信商圈"),
    /**
     * 买单
     */
    PAY_BILL(7, "买单"),
    /**
     * 云闪付商圈
     */
    YUNSHANFU(8, "云闪付商圈"),
    /**
     * AI识别拍照积分
     */
    AIPHOTOBONUS(9, "AI识别拍照积分"),

    /**
     * AI识别拍照积分
     */
    MeiTuanByMT(16, "美团支付即积分"),

    /**
     * AI识别拍照积分
     */
    MeiTuanByDP(17, "点评支付即积分"),
    /**
     * 美团支付即积分(团单)
     */
    MTSHOP(18, "美团支付即积分(团单)"),
    /**
     * 点评支付即积分(团单)
     */
    DPSHOP(19, "点评支付即积分(团单)"),
    ;

    ReturnChannelTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private int code;
    private String desc;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    private static final ReturnChannelTypeEnum[] VALUES = ReturnChannelTypeEnum.values();

    public static ReturnChannelTypeEnum getEnum(int code) {
        for (ReturnChannelTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
