package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * PageType
 */
public enum PageType implements CommonEnum {
    None(0, "没有选择时使用"),
    IndexPage(1, "首页"),
    UCPage(2, "个人中心页"),
    WxMiniLogin(3, "微信小程序登陆"),
    Custom(4, "自定义"),
    ShoppingIndex(5, "电商首页"),
    VipMember(6, "付费会员"),
    MemberEquity(7, "会员权益");
    
    private final int code;
    private final String desc;
    
    PageType(int code, String desc) {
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

    /**
     * 根据code获取枚举
     *
     * @param code 代码
     * @return 枚举
     */
    public static PageType fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (PageType pageType : PageType.values()) {
            if (pageType.getCode() == code) {
                return pageType;
            }
        }
        return null;
    }
}
