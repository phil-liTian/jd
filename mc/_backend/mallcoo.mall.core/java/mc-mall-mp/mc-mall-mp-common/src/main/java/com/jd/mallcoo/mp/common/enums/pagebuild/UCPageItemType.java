package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum UCPageItemType implements CommonEnum {
    UserInfo(1, "会员信息"),
    UserCard(2, "会员卡"),
    FunctionModel(3, "功能模块"),
    Row(9, "通用行组件"),
    Article(12, "富文本"),
    Custom(13, "自定义组件");
    
    private final int code;
    private final String desc;
    
    UCPageItemType(int code, String desc) {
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
