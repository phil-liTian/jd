package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 活动任务状态
 */
public enum PromotionTaskStatus implements CommonEnum {
    None(0, "初始化"),
    Queue(1, "排队中"),
    Executing(2, "执行中"),
    Success(3, "成功"),
    Failure(4, "失败");
    
    private final int code;
    private final String desc;
    
    PromotionTaskStatus(int code, String desc) {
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
