package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 统计渠道
 */
public enum CanalType implements CommonEnum {
    
    APP(1, "APP"),
    WX(2, "微信"),
    LAPP(3, "轻应用"),
    NewAPP(4, "APP");
    
    private final int code;
    private final String desc;
    
    CanalType(int code, String desc) {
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
