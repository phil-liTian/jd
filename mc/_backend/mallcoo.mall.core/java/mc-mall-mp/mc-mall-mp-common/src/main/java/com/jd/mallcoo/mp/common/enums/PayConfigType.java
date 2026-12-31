package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 支付配置类型
 */
public enum PayConfigType implements CommonEnum {
    Mall(1, "商场"),
    Shop(2, "商家");
    
    private final int code;
    private final String desc;
    
    PayConfigType(int code, String desc) {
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