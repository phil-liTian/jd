package com.jd.mallcoo.mp.common.enums.pqrcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 打开方式
 */
public enum OpenModeType implements CommonEnum {
    Message(0, "扫码接收微信消息"),
    MiniProgram(1, "扫码打开小程序");
    
    private final int code;
    private final String desc;
    
    OpenModeType(int code, String desc) {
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
