package com.jd.mallcoo.mp.common.enums.app;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * DeviceType
 */
public enum DeviceType implements CommonEnum {
    Android(1, "安卓"),
    IOS(2, "苹果");
    
    private final int code;
    private final String desc;
    
    DeviceType(int code, String desc) {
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
