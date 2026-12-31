package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * SNS事件类型
 */
public enum SNSEventType implements CommonEnum {
    
    Subscribe(1, "订阅"),
    UnSubscribe(2, "取消订阅");
    
    private final int code;
    private final String desc;
    
    SNSEventType(int code, String desc) {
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
