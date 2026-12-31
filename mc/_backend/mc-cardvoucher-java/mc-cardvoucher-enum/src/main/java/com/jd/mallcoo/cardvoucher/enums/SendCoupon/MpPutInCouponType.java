package com.jd.mallcoo.cardvoucher.enums.SendCoupon;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 第三方发券类型
 */
public enum MpPutInCouponType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * BI
     */
    BI(1, "BI"),

    /**
     * 后台
     */
    MP(2, "后台"),

    /**
     * 营销计划
     */
    Marketing(3, "营销计划");

    private final int code;
    private final String desc;

    MpPutInCouponType(int code, String desc) {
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
