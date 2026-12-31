package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 收藏类型
 */
public enum FavoriteType implements CommonEnum {
    
    Mall(1, "商场"),
    Brand(2, "品牌"),
    Shop(3, "商户");
    
    private final int code;
    private final String desc;
    
    FavoriteType(int code, String desc) {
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
