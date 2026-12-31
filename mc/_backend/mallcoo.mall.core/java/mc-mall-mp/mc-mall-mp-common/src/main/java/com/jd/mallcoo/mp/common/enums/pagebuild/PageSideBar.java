package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageSideBar implements CommonEnum {
    DrawerBar(1, "抽屉侧边栏"),
    FloatBar(2, "悬浮侧边栏"),
    Style3(3, "侧边栏样式3（新天地）"),
    Style4(4, "新增导航样式");
    
    private final int code;
    private final String desc;
    
    PageSideBar(int code, String desc) {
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
