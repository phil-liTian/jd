package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 奖励类型
 */
public enum RewardType implements CommonEnum {
    
    Bonus(1, "积分奖励"),
    CardVoucher(2, "券奖励"),
    Lottery(3, "抽奖奖励");
    
    private final int code;
    private final String desc;
    
    RewardType(int code, String desc) {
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
