package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 电影接口类型
 */
public enum MovieInterfaceType implements CommonEnum {
    
    DingXinTest(1, "鼎新测试库"),
    DingXin(101, "鼎新生产库");
    
    private final int code;
    private final String desc;
    
    MovieInterfaceType(int code, String desc) {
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
