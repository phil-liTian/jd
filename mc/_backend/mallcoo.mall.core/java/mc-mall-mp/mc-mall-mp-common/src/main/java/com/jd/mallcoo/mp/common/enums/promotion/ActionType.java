package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 动作类型
 */
public enum ActionType implements CommonEnum {
    None(0, "初始化"),
    RefundStock(1, "退库存"),
    RefundBonus(2, "退积分"),
    RefundAmount(4, "退钱"),
    RefundCoupon(8, "退券"),
    SendCoupon(16, "发券");
    
    private final int code;
    private final String desc;
    
    ActionType(int code, String desc) {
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
