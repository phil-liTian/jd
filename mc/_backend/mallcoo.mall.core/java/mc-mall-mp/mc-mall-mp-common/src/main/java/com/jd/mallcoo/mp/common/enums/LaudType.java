package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 点赞类型
 */
public enum LaudType implements CommonEnum {
    
    Shop(1, "商户"),
    Movie(2, "电影"),
    Article(3, "文章");
    
    private final int code;
    private final String desc;
    
    LaudType(int code, String desc) {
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
