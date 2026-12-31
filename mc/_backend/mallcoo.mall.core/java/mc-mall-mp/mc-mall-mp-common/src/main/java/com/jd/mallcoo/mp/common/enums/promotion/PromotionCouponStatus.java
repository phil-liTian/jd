package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 发券状态
 */
public enum PromotionCouponStatus implements CommonEnum {
    None(1, "初始化"),
    SendSuccess(10, "发券成功"),
    SendFaile(20, "发券失败"),
    Sending(30, "发券中");
    
    private final int code;
    private final String desc;
    
    PromotionCouponStatus(int code, String desc) {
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
