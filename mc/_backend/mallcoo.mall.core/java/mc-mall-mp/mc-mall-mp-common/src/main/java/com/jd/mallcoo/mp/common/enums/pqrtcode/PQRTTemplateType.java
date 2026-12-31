package com.jd.mallcoo.mp.common.enums.pqrtcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 模板类型
 */
public enum PQRTTemplateType implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Horizontal(1, "横向"),
    Vertical(2, "纵向");
    
    private final int code;
    private final String desc;
    
    PQRTTemplateType(int code, String desc) {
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
