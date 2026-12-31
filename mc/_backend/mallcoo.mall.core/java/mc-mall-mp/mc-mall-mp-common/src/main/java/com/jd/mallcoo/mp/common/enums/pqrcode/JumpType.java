package com.jd.mallcoo.mp.common.enums.pqrcode;

import lombok.Getter;

/**
 * 跳转类型枚举
 * 对应 .NET: JumpType
 */
@Getter
public enum JumpType {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 抽奖
     */
    Lottery(1, "抽奖"),

    /**
     * 领券页面
     */
    GetCouponPage(2, "领券页面"),

    /**
     * 积分领取页面
     */
    GetPointsPage(3, "积分领取页面"),

    /**
     * 活动
     */
    Activity(4, "活动"),

    /**
     * 优惠
     */
    Preferential(5, "优惠"),

    /**
     * 外部链接
     */
    Link(6, "外部链接");

    private final int code;
    private final String description;

    JumpType(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public static JumpType fromCode(int code) {
        for (JumpType type : values()) {
            if (type.code == code) {
                return type;
            }
        }
        return None;
    }
}