package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageNaviRightStyle implements CommonEnum {
    None(0, "无"),
    Photo(1, "图片/【页面管理：自定义按钮是1】"),
    CustomerButton(2, "自定义按钮/【页面管理：常用功能是2】");
    
    private final int code;
    private final String desc;
    
    PageNaviRightStyle(int code, String desc) {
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
