package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户租赁方式
 */
public enum ShopLeaseType implements CommonEnum {

    FixedRent(1, "固定租金"),
    Proportionate(2, "抽成比例"),
    Both(3, "固定+抽成");
    
    private final int code;
    private final String desc;
    
    ShopLeaseType(int code, String desc) {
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
