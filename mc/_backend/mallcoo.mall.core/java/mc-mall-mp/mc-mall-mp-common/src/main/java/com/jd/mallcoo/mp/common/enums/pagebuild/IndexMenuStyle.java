package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum IndexMenuStyle implements CommonEnum {
    Three(3, "每行3个菜单"),
    Four(4, "每行4个菜单"),
    Five(5, "每行5个菜单"),
    OneLevel_NRows(101, "一级 多行结构"),
    TwoLevel_LeftRight(102, "两级 左右结构 （第二级是多行结构）"),
    TwoLevel_UpDown(103, "两级 上下结构 （第二级是左右结构）");
    
    private final int code;
    private final String desc;
    
    IndexMenuStyle(int code, String desc) {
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
