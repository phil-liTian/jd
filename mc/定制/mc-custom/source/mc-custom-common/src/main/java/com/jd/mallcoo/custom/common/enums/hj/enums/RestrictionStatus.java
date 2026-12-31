package com.jd.mallcoo.custom.common.enums.hj.enums;

/**
 * 黑名单限制状态枚举
 */
public enum RestrictionStatus {
    /**
     * 限制中
     */
    RESTRICTING(1, "限制中"),
    
    /**
     * 已解除_手动
     */
    RELEASED_MANUAL(2, "已解除_手动"),
    
    /**
     * 已解除_自动
     */
    RELEASED_AUTO(3, "已解除_自动");

    private final int code;
    private final String desc;

    RestrictionStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static RestrictionStatus getByCode(int code) {
        for (RestrictionStatus status : RestrictionStatus.values()) {
            if (status.getCode() == code) {
                return status;
            }
        }
        return null;
    }
}