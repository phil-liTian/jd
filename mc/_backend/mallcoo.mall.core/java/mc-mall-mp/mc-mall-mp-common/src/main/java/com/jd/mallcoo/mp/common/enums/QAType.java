package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 提问类型
 */
public enum QAType implements CommonEnum {
    
    Question(1, "提问"),
    Answer(2, "回答");
    
    private final int code;
    private final String desc;
    
    QAType(int code, String desc) {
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
