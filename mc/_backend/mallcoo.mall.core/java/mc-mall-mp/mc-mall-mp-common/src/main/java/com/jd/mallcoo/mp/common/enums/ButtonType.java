package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 按钮类型
 */
public enum ButtonType implements CommonEnum {
    
    ButtonOne(1, "功能按钮1"),
    ButtonTwo(2, "功能按钮2");
    
    private final int code;
    private final String desc;
    
    ButtonType(int code, String desc) {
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
