package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 商户、商场的优惠活动团购类型
 */
public enum ShopPromotionType implements CommonEnum {
    
    Cash(1, "代金券"),
    Discount(2, "折扣券"),
    Exchange(3, "兑换"),
    Promotion(4, "优惠券"),
    Park(5, "停车券"),
    Group(6, "团购");
    
    private final int code;
    private final String desc;
    
    ShopPromotionType(int code, String desc) {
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
