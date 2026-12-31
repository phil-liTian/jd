package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 回复类型
 */
public enum ReplyType implements CommonEnum {
    
    Text(1, "文本"),
    RichText(2, "图文"),
    MultRichText(3, "多图文");
    
    private final int code;
    private final String desc;
    
    ReplyType(int code, String desc) {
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
