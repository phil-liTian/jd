package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 积分状态
 */
public enum PromotionBonusStatus implements CommonEnum {
    None(0, "初始化"),
    DeductingSuccess(10, "扣减成功"),
    DeductingFaile(20, "扣减失败"),
    ReturnSuccess(30, "退还成功"),
    ReturnFaile(40, "退还失败"),
    Returning(50, "退还中");
    
    private final int code;
    private final String desc;
    
    PromotionBonusStatus(int code, String desc) {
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
