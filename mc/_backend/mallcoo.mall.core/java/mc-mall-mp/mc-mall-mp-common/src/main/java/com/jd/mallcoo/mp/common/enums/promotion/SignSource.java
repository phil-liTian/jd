package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 线上
 */
public enum SignSource implements CommonEnum {
    OnLine(1, "线上"),
    LineDown(2, "线下");
    
    private final int code;
    private final String desc;
    
    SignSource(int code, String desc) {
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
