package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum CustomSysType implements CommonEnum {
    H5(1, "H5"),
    WechatApplet(2, "微信小程序"),
    WechatPlug(4, "微信插件"),
    AlipayApplet(8, "支付宝小程序"),
    AlipayPlug(16, "支付宝插件");
    
    private final int code;
    private final String desc;
    
    CustomSysType(int code, String desc) {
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
