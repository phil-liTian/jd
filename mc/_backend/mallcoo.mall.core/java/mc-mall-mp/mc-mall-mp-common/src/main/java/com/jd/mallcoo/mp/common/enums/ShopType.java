package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户类型
 */
public enum ShopType implements CommonEnum {
    
    Normal(1, "普通"),
    Restaurant(2, "餐饮"),
    Cinema(3, "影院"),
    KTV(4, "KTV"),
    SkatingRink(5, "冰场"),
    PublicFacilities(6, "公共设施");
    
    private final int code;
    private final String desc;
    
    ShopType(int code, String desc) {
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
