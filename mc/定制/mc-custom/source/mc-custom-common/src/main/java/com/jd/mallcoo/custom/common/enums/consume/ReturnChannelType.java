package com.jd.mallcoo.custom.common.enums.consume;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-05-28
 */
public enum ReturnChannelType implements CommonEnum {
    /**
     * 后台
     */
    Backstage(1, "后台"),
    /**
     * 开放接口
     */
    OpenInterface(2, "开放接口"),
    /**
     * 支付宝口碑
     */
    AliPay(3, "支付宝口碑"),
    /**
     * 积分商城
     */
    BonusMall(4, "积分商城"),
    /**
     * 天猫云Mall
     */
    TMallCloudMall(5, "天猫云Mall"),
    /**
     * 微信商圈
     */
    WeiXinMall(6, "微信商圈"),
    /**
     * 买单
     */
    PayBill(7, "买单"),
    /**
     * 云闪付商圈
     */
    Yunshanfu(8, "云闪付商圈");
    private final int code;
    private final String desc;

    ReturnChannelType(int code, String desc) {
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
