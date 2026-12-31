package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 领取平台类型
 * @deprecated 已废弃
 */
@Deprecated
public enum OPType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * Web端
     */
    Web(2, "Web端"),

    /**
     * 微信
     */
    WeiXin(3, "微信"),

    /**
     * IOS
     */
    IOS(4, "IOS"),

    /**
     * 安卓
     */
    Android(5, "安卓");

    private final int code;
    private final String desc;

    OPType(int code, String desc) {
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
