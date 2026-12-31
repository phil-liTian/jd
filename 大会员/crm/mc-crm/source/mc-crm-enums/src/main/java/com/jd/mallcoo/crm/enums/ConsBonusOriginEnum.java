package com.jd.mallcoo.crm.enums;

/**
 * 积分类型
 */
public enum ConsBonusOriginEnum {
    /**
     * 未配置
     */
    NONE(0, "未配置"),
    /// <summary>
    /// posbox
    /// </summary>

    POS_BOX(1, "POSBOX"),
    /// <SUMMARY>
    /// 扫码积分
    /// </SUMMARY>

    BIG_POS(2, "扫码积分"),
    /// <SUMMARY>
    /// 客服台积分
    /// </SUMMARY>

    CRM_RECORD(3, "客服台积分"),
    /// <SUMMARY>
    /// 拍照积分
    /// </SUMMARY>

    PHOTO_BONUS(4, "拍照积分"),
    /// <SUMMARY>
    /// POS机
    /// </SUMMARY>

    POS(5, "POS机"),
    /// <SUMMARY>
    /// 线下CRM
    /// </SUMMARY>

    CRM(6, "线下CRM"),
    /// <SUMMARY>
    /// 暂时只对接了口碑
    /// </SUMMARY>
    //[DESCRIPTION("口碑")]
    ALI_PAY(7, "口碑"),
    /// <SUMMARY>
    /// 平安付
    /// </SUMMARY>

    PA_PAY(8, "平安付"),
    /// <SUMMARY>
    /// 点评
    /// </SUMMARY>

    MEI_TUAN(9, "点评"),
    /// <SUMMARY>
    /// 天猫云MALL
    /// </SUMMARY>

    TMALL_CLOUD_MALL(10, "天猫云MALL"),
    /// <SUMMARY>
    /// 微信商圈
    /// </SUMMARY>

    WEI_XIN_MALL(11, "微信商圈"),
    /// <SUMMARY>
    /// 积分商城
    /// </SUMMARY>

    BONUS_MALL(12, "积分商城"),
    /// <SUMMARY>
    /// 买单
    /// </SUMMARY>

    PAY_BILL(13, "买单"),

    YUNSHANFU(14, "云闪付商圈"),

    AIPHOTOBONUS(15, "AI识别拍照积分"),

    MeiTuanByMT(16, "美团支付即积分"),

    MeiTuanByDP(17, "点评支付即积分"),

    MTSHOP(18, "美团支付即积分(团单)"),

    DPSHOP(19, "点评支付即积分(团单)")
    ;

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final ConsBonusOriginEnum[] VALUES = ConsBonusOriginEnum.values();

    ConsBonusOriginEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ConsBonusOriginEnum getEnum(int code) {
        for (ConsBonusOriginEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
