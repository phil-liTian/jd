package com.jd.mallcoo.mp.common.enums;

import lombok.Getter;

/**
 * 系统功能列表枚举
 * 对应 .NET: MSysfunctionList
 */
@Getter
public enum MSysfunctionList {

    ALL(0, "全部"),
    MALL_INFO(1, "商场信息"),
    SHOP_INFO(2, "商户信息"),
    ACTIVITY(3, "活动管理"),
    COUPON(4, "优惠券管理"),
    MEMBER(5, "会员管理"),
    PAGE(6, "页面管理"),
    SYSTEM(7, "系统设置"),
    REPORT(8, "报表管理"),
    OTHER(99, "其他");

    private final int code;
    private final String name;

    MSysfunctionList(int code, String name) {
        this.code = code;
        this.name = name;
    }

    public static MSysfunctionList fromCode(int code) {
        for (MSysfunctionList item : values()) {
            if (item.code == code) {
                return item;
            }
        }
        return OTHER;
    }
}
