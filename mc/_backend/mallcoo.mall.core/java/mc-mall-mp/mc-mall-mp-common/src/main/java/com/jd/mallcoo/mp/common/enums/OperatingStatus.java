package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 营业状态
 */
public enum OperatingStatus implements CommonEnum {
    
    Open(1, "营业中"),
    Close(2, "停止营业"),
    Decorating(3, "装修中"),
    OpenSoon(4, "即将开业");
    
    private final int code;
    private final String desc;
    
    OperatingStatus(int code, String desc) {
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
