package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 手机操作系统类型
 */
public enum MobileOSType implements CommonEnum {
    Android(1, "Android"),
    iOS(2, "iOS"),
    WP(3, "WindowsPhone");
    
    private final int code;
    private final String desc;
    
    MobileOSType(int code, String desc) {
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