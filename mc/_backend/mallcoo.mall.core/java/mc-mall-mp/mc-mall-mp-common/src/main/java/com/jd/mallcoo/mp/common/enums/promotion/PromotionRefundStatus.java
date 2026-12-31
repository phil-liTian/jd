package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 退款状态
 */
public enum PromotionRefundStatus implements CommonEnum {
    None(0, "初始化"),
    NotRefund(1, "未退款"),
    RefundAudit(2, "退款审核中"),
    Refunding(8, "退款中"),
    Refunded(16, "已退款");
    
    private final int code;
    private final String desc;
    
    PromotionRefundStatus(int code, String desc) {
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
