package com.jd.mallcoo.mp.common.enums.ics;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 小程序客服 | 1
 */
public enum AppType implements CommonEnum {
    WeApp(1, "小程序客服"),
    Mall_Manager(2, "猫管家客服"),
    OnlineRetailer(3, "电商客服");
    
    private final int code;
    private final String desc;
    
    AppType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static AppType fromCode(Integer appType) {
        return CommonEnum.getEnum(appType, AppType.class);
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
