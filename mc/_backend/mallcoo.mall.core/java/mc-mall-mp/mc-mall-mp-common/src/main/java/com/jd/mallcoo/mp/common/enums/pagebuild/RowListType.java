package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * RowListType
 */
public enum RowListType implements CommonEnum {
    None(0, "无列表"),
    StaticPhoto(11, "固定图片列表"),
    StaticText(12, "固定文本列表"),
    StaticRichText(13, "固定图文列表"),
    DynamicPhoto(21, "动态图片列表"),
    DynamicText(22, "动态文本列表"),
    DynamicRichText(23, "动态图文列表");
    
    private final int code;
    private final String desc;
    
    RowListType(int code, String desc) {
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
