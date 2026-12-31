package com.jd.mallcoo.open.api.web.client.user.response;

/**
 * 异步开卡状态枚举
 */
public enum SyncState {
    /** 不存在 */
    NOT_EXIS(0),
    /** 处理中 */
    PROCESSING(1),
    /** 成功 */
    SUCCESS(2),
    /** 失败 */
    FAIL(3);

    private final int value;

    SyncState(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static SyncState fromValue(Integer value) {
        if (value == null) return null;
        for (SyncState state : values()) {
            if (state.value == value) {
                return state;
            }
        }
        return null;
    }
}