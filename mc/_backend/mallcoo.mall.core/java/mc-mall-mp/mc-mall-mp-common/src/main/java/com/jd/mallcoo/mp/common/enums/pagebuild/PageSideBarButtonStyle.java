package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageSideBarButtonStyle implements CommonEnum {
    Icon_TextTitle(1, "图标+文字标题"),
    Icon_PhotoTitle(2, "图标+图片标题");
    
    private final int code;
    private final String desc;
    
    PageSideBarButtonStyle(int code, String desc) {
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
