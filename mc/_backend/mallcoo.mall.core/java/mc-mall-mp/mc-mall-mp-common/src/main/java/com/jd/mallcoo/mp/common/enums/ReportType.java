package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 报表类型
 */
public enum ReportType implements CommonEnum {
    
    Daily(1, "日报"),
    Weekly(2, "周报"),
    Monthly(3, "月报");
    
    private final int code;
    private final String desc;
    
    ReportType(int code, String desc) {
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
