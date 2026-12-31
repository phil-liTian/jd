package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageNaviLeftStyle implements CommonEnum {
    None(0, "无"),
    PhotoArticle(1, "图文");
    
    private final int code;
    private final String desc;
    
    PageNaviLeftStyle(int code, String desc) {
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
