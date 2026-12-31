package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * TemplateType
 */
public enum TemplateType implements CommonEnum {
    Title(1, "标题模板"),
    Photo(2, "图片模板"),
    RichText(3, "图文模板"),
    Dynamic(4, "动态模板"),
    LessPhoto(21, "少图模板"),
    Photo3(23, "三图模板"),
    Photo4(24, "四图模板"),
    MorePhoto(29, "多图模板");
    
    private final int code;
    private final String desc;
    
    TemplateType(int code, String desc) {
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
