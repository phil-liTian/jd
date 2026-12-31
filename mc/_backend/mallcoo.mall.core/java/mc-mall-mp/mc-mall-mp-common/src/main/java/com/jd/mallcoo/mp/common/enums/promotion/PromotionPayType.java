package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 报名支付方式
 */
public enum PromotionPayType implements CommonEnum {
    Free(0, "免费"),
    AllBonus(1, "全积分"),
    AllMoney(2, "全金额"),
    Mixed(3, "混合支付");
    
    private final int code;
    private final String desc;
    
    PromotionPayType(int code, String desc) {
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
