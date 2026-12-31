package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 用户阅读类型
 */
public enum ReadType implements CommonEnum {
    
    MallComment(1, "商场反馈互动"),
    Notification(2, "通知");
    
    private final int code;
    private final String desc;
    
    ReadType(int code, String desc) {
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
