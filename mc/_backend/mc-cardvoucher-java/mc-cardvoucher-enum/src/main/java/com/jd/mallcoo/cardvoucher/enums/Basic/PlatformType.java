package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券平台类别枚举（与Mc.CouponCenter.Enum.PlatformType 保持一致）
 */
public enum PlatformType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 商场券
     */
    Mallcoo(1, "商场券"),

    /**
     * 微信券
     */
    Weixin(3, "微信券"),

    /**
     * 武商券
     */
    WuShang(5, "武商券"),

    /**
     * 云闪付券
     */
    YunShanFu(6, "云闪付券"),

    /**
     * 昂捷券
     */
    Enjoyit(7, "昂捷券"),

    /**
     * 科传券
     */
    KeChuan(8, "科传券"),

    /**
     * 宜家券
     */
    Ikea(9, "宜家券");

    private final int code;
    private final String desc;

    PlatformType(int code, String desc) {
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
