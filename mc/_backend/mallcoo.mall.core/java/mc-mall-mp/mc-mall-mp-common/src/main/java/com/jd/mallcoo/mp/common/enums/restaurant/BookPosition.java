package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * BookPosition
 */
public enum BookPosition implements CommonEnum {
    Hall(10, "大厅"),
    Box(20, "包房"),
    MustBox(30, "必须包房");
    
    private final int code;
    private final String desc;
    
    BookPosition(int code, String desc) {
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
