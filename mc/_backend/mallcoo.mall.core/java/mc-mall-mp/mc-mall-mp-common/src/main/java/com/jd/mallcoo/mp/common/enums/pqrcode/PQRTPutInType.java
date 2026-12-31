package com.jd.mallcoo.mp.common.enums.pqrcode;

import lombok.Getter;

/**
 * PQR投放类型枚举
 * 对应 .NET: PQRTPutInType
 */
@Getter
public enum PQRTPutInType {
    SHOP(1, "商家"),
    MALL(2, "商场"),
    ACTIVITY(3, "活动"),
    COUPON(4, "优惠券"),
    MEMBER(5, "会员"),
    OTHER(6, "其他");

    private final int code;
    private final String description;

    PQRTPutInType(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public static PQRTPutInType fromCode(int code) {
        for (PQRTPutInType type : values()) {
            if (type.code == code) {
                return type;
            }
        }
        return OTHER;
    }
}
