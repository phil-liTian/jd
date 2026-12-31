package com.jd.paas.custom.common.enums;

/**
 * 体验活动状态枚举
 */
public enum ExperienceActivityStatusEnum implements CommonEnum {
    
    PENDING(0, "待发布"),
    ENABLED(1, "启用"),
    DISABLED(2, "停用"),
    DELETED(-1, "删除");
    
    private final int code;
    private final String desc;
    
    ExperienceActivityStatusEnum(int code, String desc) {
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