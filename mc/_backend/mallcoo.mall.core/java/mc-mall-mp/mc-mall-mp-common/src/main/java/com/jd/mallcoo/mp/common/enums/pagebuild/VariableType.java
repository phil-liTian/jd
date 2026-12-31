package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * VariableType
 */
public enum VariableType implements CommonEnum {
    Title(1, "标题"),
    SubTitle(2, "副标题"),
    Remark(3, "备注"),
    Photo(4, "图片"),
    Url(5, "链接"),
    TimeRegion(11, "时间区间"),
    CountDown(12, "倒计时"),
    RowWhole(100, "行整体（用于配置行整体的边距：上、左右、图片间隔）");
    
    private final int code;
    private final String desc;
    
    VariableType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    public static VariableType fromcode(Integer code) {
        if (code == null) {
            return null;
        }
        for (VariableType type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }

    public static VariableType fromCode(Integer code) {
        return fromcode(code);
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
