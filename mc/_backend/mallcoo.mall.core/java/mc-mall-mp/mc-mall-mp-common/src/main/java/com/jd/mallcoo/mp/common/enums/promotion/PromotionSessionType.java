package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 活动场次类型
 */
public enum PromotionSessionType implements CommonEnum {
    Single(1, "单场次"),
    Multi(2, "多场次"),
    Cycle(3, "周期场次");
    
    private final int code;
    private final String desc;
    
    PromotionSessionType(int code, String desc) {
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
