package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * ContentConfigItem
 */
public enum ContentConfigItem implements CommonEnum {
    Title(1, "标题"),
    SubTitle(2, "副标题"),
    Remark(3, "备注"),
    Photo(4, "图片"),
    Url(5, "链接");
    
    private final int code;
    private final String desc;
    
    ContentConfigItem(int code, String desc) {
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
