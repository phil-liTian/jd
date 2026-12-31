package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 组织架构方类型
 */
public enum OrgType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 可发放方
     */
    Send(1, "可发放方"),

    /**
     * 可核销方
     */
    Verify(2, "可核销方");

    private final int code;
    private final String desc;

    OrgType(int code, String desc) {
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
