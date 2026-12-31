package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 新闻类型
 */
public enum NewsType implements CommonEnum {
    
    NewFunction(1, "新功能"),
    Announcement(2, "公告");
    
    private final int code;
    private final String desc;
    
    NewsType(int code, String desc) {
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
