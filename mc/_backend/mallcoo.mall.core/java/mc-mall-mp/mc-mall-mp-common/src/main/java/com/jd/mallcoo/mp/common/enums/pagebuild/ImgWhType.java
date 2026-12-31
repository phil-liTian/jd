package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * ImgWhType
 */
public enum ImgWhType implements CommonEnum {
    None(0, "0|不限"),
    WH(1, "1|精确限宽高"),
    Width(2, "2|精确限宽"),
    Height(3, "3|精确限高"),
    InWH(11, "11|限宽高以内"),
    InWidth(12, "12|限宽以内"),
    InHeight(13, "13|限高以内"),
    WHRatio(20, "20|宽高比例");
    
    private final int code;
    private final String desc;
    
    ImgWhType(int code, String desc) {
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
