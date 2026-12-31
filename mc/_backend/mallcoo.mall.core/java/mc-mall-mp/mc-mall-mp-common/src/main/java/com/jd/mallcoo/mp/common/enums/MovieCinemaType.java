package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 影院配置类型
 */
public enum MovieCinemaType implements CommonEnum {
    
    MySelf(0, "访问自己接口"),
    WebView(1, "访问webView"),
    Sale(2, "第三方售票接口");
    
    private final int code;
    private final String desc;
    
    MovieCinemaType(int code, String desc) {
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
