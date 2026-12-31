package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum JumpType implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Lottery(1, "抽奖"),
    GetCouponPage(2, "领券页面"),
    GetPointsPage(3, "积分领取页面"),
    Activity(4, "活动"),
    Preferential(5, "优惠"),
    Link(6, "外部链接");
    
    private final int code;
    private final String desc;
    
    JumpType(int code, String desc) {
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
