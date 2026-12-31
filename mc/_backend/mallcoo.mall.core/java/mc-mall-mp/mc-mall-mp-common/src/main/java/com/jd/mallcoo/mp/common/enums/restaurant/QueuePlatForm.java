package com.jd.mallcoo.mp.common.enums.restaurant;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 排号平台枚举
 */
public enum QueuePlatForm implements CommonEnum {
    MallCoo(0, "猫酷"),
    MeiWeiBuYongDeng(2, "meiweibuyongdeng");
    
    private final int code;
    private final String desc;
    
    QueuePlatForm(int code, String desc) {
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
