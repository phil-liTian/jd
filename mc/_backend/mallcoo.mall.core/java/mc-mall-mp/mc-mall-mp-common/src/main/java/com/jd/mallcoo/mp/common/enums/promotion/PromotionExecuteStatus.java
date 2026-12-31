package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 优惠订单执行状态
 */
public enum PromotionExecuteStatus implements CommonEnum {
    None(0, "初始化"),
    Queue(1, "排队中"),
    Executing(2, "执行中"),
    Success(3, "成功"),
    PartSuccess(4, "部分成功"),
    Failure(5, "失败");
    
    private final int code;
    private final String desc;
    
    PromotionExecuteStatus(int code, String desc) {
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
