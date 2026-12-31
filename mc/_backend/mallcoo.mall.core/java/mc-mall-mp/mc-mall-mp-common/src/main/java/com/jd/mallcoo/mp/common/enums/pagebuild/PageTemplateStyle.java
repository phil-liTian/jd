package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageTemplateStyle implements CommonEnum {
    Normal(1, "默认"),
    SideBar(2, "侧边栏"),
    FullScreen(3, "全屏滚屏"),
    ThirdIndex(9, "第三方首页"),
    NewTemplate1(11, "小程序首页新模板1"),
    NewTemplate2(12, "小程序首页新模板2"),
    NewTemplate3(13, "小程序首页新模板3"),
    NewTemplate4(14, "小程序首页新模板4"),
    Uc1(101, "个人中心模板1"),
    Uc2(102, "个人中心模板2"),
    Uc3(103, "个人中心模板3"),
    Uc4(104, "个人中心模板4"),
    Uc5(105, "个人中心模板5"),
    UcThirdIndex(109, "第三方个人中心"),
    ShoppingIndexTemplate1(121, "电商首页模板1"),
    VipMemberTemplate1(122, "付费会员首页模板1"),
    VipMemberTemplate2(123, "付费会员首页模板2"),
    MemberEquityTemplate1(133, "会员权益模板");
    
    private final int code;
    private final String desc;
    
    PageTemplateStyle(int code, String desc) {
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
