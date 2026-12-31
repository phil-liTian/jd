package com.jd.mallcoo.custom.common.enums.consume;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-05-28
 */
public enum ConsBonusOriginEnum implements CommonEnum {
    /**
     * posbox
     */
    PosBox(1, "posbox"),
    /**
     * 扫码积分
     */
    BigPos(2, "扫码积分"),
    /**
     * 客服台积分
     */
    CRMRecord(3, "客服台积分"),
    /**
     * 拍照积分
     */
    PhotoBonus(4, "拍照积分"),
    /**
     * pos机
     */
    Pos(5, "pos机"),
    /**
     * 线下CRM
     */
    CRM(6, "线下CRM"),
    /**
     * 口碑
     */
    AliPay(7, "口碑"),
    /**
     * 平安付
     */
    PaPay(8, "平安付"),
    /**
     * 点评
     */
    MeiTuan(9, "点评"),
    /**
     * 天猫云Mall
     */
    TMallCloudMall(10, "天猫云Mall"),
    /**
     * 微信商圈
     */
    WeiXinMall(11, "微信商圈"),
    /**
     * 积分商城
     */
    BonusMall(12, "积分商城"),
    /**
     * 买单
     */
    PayBill(13, "买单"),
    /**
     * 云闪付商圈
     */
    Yunshanfu(14, "云闪付商圈"),
    /**
     * AI识别拍照积分
     */
    AIPhotoBonus(15, "AI识别拍照积分");
    private final int code;
    private final String desc;

    ConsBonusOriginEnum(int code, String desc) {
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
