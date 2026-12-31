package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 退款单状态
 */
public enum PromotionRefundOrderStatus implements CommonEnum {
    None(0, "初始化"),
    Refunding(10, "退还中"),
    RefundSuccess(20, "退还成功"),
    RefundFaile(30, "退还失败"),
    RefundAudit(40, "退款待审核"),
    CancelRefund(50, "取消退款"),
    RefundAuditing(60, "待退款"),
    RefundAuditReject(70, "退款审核驳回");
    
    private final int code;
    private final String desc;
    
    PromotionRefundOrderStatus(int code, String desc) {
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
