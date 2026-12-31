package com.jd.mallcoo.open.api.web.client.promotion.response;

/**
 * 促销用途类型枚举
 */
public enum UsedForType {
    ACTIVITY(1),
    PROMOTION(2);

    private final int value;

    UsedForType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}