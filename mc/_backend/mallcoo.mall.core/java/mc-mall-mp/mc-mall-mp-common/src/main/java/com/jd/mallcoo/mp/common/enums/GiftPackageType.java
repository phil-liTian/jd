package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 礼包类型
 */
public enum GiftPackageType implements CommonEnum {
    
    Register(1, "会员注册"),
    PerfectData(2, "完善个人资料");
    
    private final int code;
    private final String desc;
    
    GiftPackageType(int code, String desc) {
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
