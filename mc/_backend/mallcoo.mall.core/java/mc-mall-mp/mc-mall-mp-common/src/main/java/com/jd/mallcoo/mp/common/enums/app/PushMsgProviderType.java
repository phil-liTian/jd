package com.jd.mallcoo.mp.common.enums.app;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * PushMsgProviderType
 */
public enum PushMsgProviderType implements CommonEnum {
    Umeng(1, "Umeng"),
    Apns(2, "Apns");
    
    private final int code;
    private final String desc;
    
    PushMsgProviderType(int code, String desc) {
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
