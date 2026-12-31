package com.jd.mallcoo.mp.common.enums.koubeicoupon;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 核销方
 */
public enum UseType implements CommonEnum {
    Mall(1, "商场核销"),
    Shop(2, "商户核销");
    
    private final int code;
    private final String desc;
    
    UseType(int code, String desc) {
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
