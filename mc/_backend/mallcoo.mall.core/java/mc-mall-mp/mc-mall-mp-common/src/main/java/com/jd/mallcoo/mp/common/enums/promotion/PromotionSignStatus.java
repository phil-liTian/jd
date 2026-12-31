package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 报名状态
 */
public enum PromotionSignStatus implements CommonEnum {
    None(0, "初始化"),
    UnAudited(10, "待审核"),
    SignSuccess(20, "报名成功"),
    SignFaile(30, "报名失败");
    
    private final int code;
    private final String desc;
    
    PromotionSignStatus(int code, String desc) {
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
