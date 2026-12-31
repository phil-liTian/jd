package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 微信菜单发布状态
 */
public enum WeixinMenuPubStatus implements CommonEnum {
    
    Normal(0, "未发布"),
    Using(1, "使用中"),
    Expired(2, "已过期"),
    USING(1, "使用中"),
    EXPIRED(2, "已过期");
    
    private final int code;
    private final String desc;
    
    WeixinMenuPubStatus(int code, String desc) {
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
