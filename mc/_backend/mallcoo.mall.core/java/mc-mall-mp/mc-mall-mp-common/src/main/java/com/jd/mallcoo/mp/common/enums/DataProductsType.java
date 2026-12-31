package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 数据产品类型
 */
public enum DataProductsType implements CommonEnum {
    
    Person(1, "Person"),
    Shop(2, "Shop"),
    Eyes(3, "Eyes");
    
    private final int code;
    private final String desc;
    
    DataProductsType(int code, String desc) {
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
