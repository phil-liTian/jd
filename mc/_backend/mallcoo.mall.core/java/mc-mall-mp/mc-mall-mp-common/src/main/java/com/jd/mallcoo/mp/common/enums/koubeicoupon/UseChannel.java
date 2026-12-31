package com.jd.mallcoo.mp.common.enums.koubeicoupon;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 核销渠道
 */
public enum UseChannel implements CommonEnum {
    Mall_Manager(1, "猫管家"),
    Backend(2, "后台"),
    KouBei(3, "口碑");
    
    private final int code;
    private final String desc;
    
    UseChannel(int code, String desc) {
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
