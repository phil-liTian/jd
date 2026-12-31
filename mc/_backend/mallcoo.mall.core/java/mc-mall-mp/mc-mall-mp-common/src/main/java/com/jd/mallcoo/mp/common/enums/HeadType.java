package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 头部模板类型
 */
public enum HeadType implements CommonEnum {
    
    TypeOne(1, "样式一"),
    TypeTwo(2, "样式二"),
    TypeThree(3, "样式三"),
    TypeFour(4, "样式四");
    
    private final int code;
    private final String desc;
    
    HeadType(int code, String desc) {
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
