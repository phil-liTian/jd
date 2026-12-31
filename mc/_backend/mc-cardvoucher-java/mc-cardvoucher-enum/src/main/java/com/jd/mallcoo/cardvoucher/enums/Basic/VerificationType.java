package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 核销类型
 */
public enum VerificationType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 不用核销
     */
    NotVerification(1, "不用核销"),

    /**
     * 商场
     */
    MallVerification(2, "商场"),

    /**
     * 商家
     */
    ShopVerification(3, "商家");

    private final int code;
    private final String desc;

    VerificationType(int code, String desc) {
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
