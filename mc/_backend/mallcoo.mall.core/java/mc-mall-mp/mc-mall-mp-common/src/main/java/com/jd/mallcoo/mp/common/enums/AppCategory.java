package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * APP 种类
 */
public enum AppCategory implements CommonEnum {
    
    MallApp(1, "商场App"),
    ShopApp(2, "商家App"),
    MallcooApp(3, "猫酷集合App"),
    Others(4, "其他App");
    
    private final int code;
    private final String desc;
    
    AppCategory(int code, String desc) {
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
