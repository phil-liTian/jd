package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 功能类别
 */
public enum FuncType implements CommonEnum {
    
    OftenFunc(1, "常用功能"),
    CustomFunc(2, "自定义功能");
    
    private final int code;
    private final String desc;
    
    FuncType(int code, String desc) {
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
