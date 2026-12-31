package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum UserInfoButtonType implements CommonEnum {
    FavorShop(1, "收藏店铺"),
    Message(2, "新消息"),
    CheckIn(3, "签到"),
    Integral(4, "积分");
    
    private final int code;
    private final String desc;
    
    UserInfoButtonType(int code, String desc) {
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
