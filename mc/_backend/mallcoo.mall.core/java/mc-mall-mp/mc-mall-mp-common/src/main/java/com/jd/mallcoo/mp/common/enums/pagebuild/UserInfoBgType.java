package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum UserInfoBgType implements CommonEnum {
    Common(1, "自定义背景图"),
    UserCard(2, "会员卡作为背景图");
    
    private final int code;
    private final String desc;
    
    UserInfoBgType(int code, String desc) {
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
