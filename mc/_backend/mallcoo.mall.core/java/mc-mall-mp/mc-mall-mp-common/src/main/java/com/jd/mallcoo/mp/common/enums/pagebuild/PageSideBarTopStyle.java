package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageSideBarTopStyle implements CommonEnum {
    UserAvatar(1, "用户头像"),
    Photo(2, "图片");
    
    private final int code;
    private final String desc;
    
    PageSideBarTopStyle(int code, String desc) {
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
