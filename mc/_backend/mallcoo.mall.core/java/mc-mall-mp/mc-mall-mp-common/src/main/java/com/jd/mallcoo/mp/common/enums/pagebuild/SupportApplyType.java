package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum SupportApplyType implements CommonEnum {
    WeixinMini(1, "微信小程序"),
    AliPayMini(2, "支付宝小程序");
    
    private final int code;
    private final String desc;
    
    SupportApplyType(int code, String desc) {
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
