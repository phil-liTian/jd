package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户模式
 */
public enum ShopMode implements CommonEnum {
    
    RealityShop(1, "实体商户"),
    VisualShop(2, "虚拟商户");
    
    private final int code;
    private final String desc;
    
    ShopMode(int code, String desc) {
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
