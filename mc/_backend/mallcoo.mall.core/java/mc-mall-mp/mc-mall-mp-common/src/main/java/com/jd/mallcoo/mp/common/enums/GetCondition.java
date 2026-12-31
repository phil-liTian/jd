package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 领取条件
 */
public enum GetCondition implements CommonEnum {
    
    OpeningCard(1, "开卡后可领"),
    OpenCardAndVerifyMobile(2, "开卡并验证手机号后可领");
    
    private final int code;
    private final String desc;
    
    GetCondition(int code, String desc) {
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
