package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 系统功能的类型
 */
public enum SysfuncOptionType implements CommonEnum {
    CustomUrl(0, "自定义链接"),
    Label(1, "标签"),
    Url(2, "url"),
    JsEvent(3, "js事件"),
    Category(4, "一级分类"),
    SubCategory(5, "二级分类"),
    Detail(6, "详情");
    
    private final int code;
    private final String desc;
    
    SysfuncOptionType(int code, String desc) {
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
