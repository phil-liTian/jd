package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 订单状态
 */
public enum PromotionOrderStatus implements CommonEnum {
    None(0, "初始化"),
    Unpay(10, "待支付"),
    Payed(20, "已支付"),
    Expired(30, "订单关闭"),
    AuditSuccess(40, "交易成功"),
    AuditFaile(50, "交易失败"),
    SubmitSuccess(60, "提交成功");
    
    private final int code;
    private final String desc;
    
    PromotionOrderStatus(int code, String desc) {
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
