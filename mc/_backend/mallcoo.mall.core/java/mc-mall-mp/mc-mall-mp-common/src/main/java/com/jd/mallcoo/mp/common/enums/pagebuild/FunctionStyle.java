package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum FunctionStyle implements CommonEnum {
    OneLevel_NRows(1, "一级 多行结构"),
    TwoLevel_LeftRight(2, "两级 左右结构 （第二级是多行结构）"),
    TwoLevel_UpDown(3, "两级 上下结构 （第二级是左右结构）");
    
    private final int code;
    private final String desc;
    
    FunctionStyle(int code, String desc) {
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
