package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 拍照积分(小票)数据来源
 */
public enum DiscernDataSource implements CommonEnum {
    
    Other(0, "其他"),
    MiniWeixin(1, "微信小程序"),
    AIM(2, "AIM(拍照积分一体机)");
    
    private final int code;
    private final String desc;
    
    DiscernDataSource(int code, String desc) {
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
