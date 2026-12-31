package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 活动支付状态
 */
public enum PromotionPayState implements CommonEnum {
    None(0, "初始化"),
    Watting(10, "待支付"),
    PaySuccess(20, "已支付"),
    PayFaile(30, "支付失败"),
    Refunding(40, "退款中"),
    RefundSuccess(50, "已退款"),
    RefundFaile(60, "退款失败"),
    IsCancel(70, "已取消");
    
    private final int code;
    private final String desc;
    
    PromotionPayState(int code, String desc) {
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
