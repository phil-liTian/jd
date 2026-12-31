package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 手机验证状态
 */
public enum MobileVerStatus implements CommonEnum {
    
    UnAuthenticate(0, "待验证"),
    Authenticated(1, "已验证");
    
    private final int code;
    private final String desc;
    
    MobileVerStatus(int code, String desc) {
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
