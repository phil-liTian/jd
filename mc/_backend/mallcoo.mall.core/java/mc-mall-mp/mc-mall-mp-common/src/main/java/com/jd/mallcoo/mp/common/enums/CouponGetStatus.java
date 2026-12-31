package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 券领取状态
 */
public enum CouponGetStatus implements CommonEnum {
    
    Received(1, "已领取"),
    UnReceived(2, "未领取");
    
    private final int code;
    private final String desc;
    
    CouponGetStatus(int code, String desc) {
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
