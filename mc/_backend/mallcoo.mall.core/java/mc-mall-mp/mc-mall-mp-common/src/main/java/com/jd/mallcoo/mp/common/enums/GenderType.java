package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 性别
 */
public enum GenderType implements CommonEnum {
    
    Unknown(0, "不明的"),
    Male(1, "男性"),
    Female(2, "女性");
    
    private final int code;
    private final String desc;
    
    GenderType(int code, String desc) {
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
