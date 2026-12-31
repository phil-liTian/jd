package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券变更平台
 */
public enum CouponChangePlatform implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * C端
     */
    Lapp(1, "C端"),

    /**
     * 后台
     */
    MP(2, "后台"),

    /**
     * 系统
     */
    System(3, "系统"),

    /**
     * 其它
     */
    Other(4, "其它");

    private final int code;
    private final String desc;

    CouponChangePlatform(int code, String desc) {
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
