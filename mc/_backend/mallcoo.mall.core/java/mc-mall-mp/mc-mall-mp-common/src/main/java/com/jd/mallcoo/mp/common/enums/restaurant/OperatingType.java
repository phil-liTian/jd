package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 营业时间类型
 */
public enum OperatingType implements CommonEnum {
    Rest(0, "休息"),
    AllDay(1, "全天"),
    TimeInterval(2, "时段");
    
    private final int code;
    private final String desc;
    
    OperatingType(int code, String desc) {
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
