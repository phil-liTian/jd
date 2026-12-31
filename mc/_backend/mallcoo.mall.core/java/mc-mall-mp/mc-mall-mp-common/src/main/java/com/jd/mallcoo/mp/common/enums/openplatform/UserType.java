package com.jd.mallcoo.mp.common.enums.openplatform;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * UserType
 */
public enum UserType implements CommonEnum {
    None(0, "无意义的"),
    SP_MP(1, "标准版后台"),
    SP_Lapp(2, "标准版应用");
    
    private final int code;
    private final String desc;
    
    UserType(int code, String desc) {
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
