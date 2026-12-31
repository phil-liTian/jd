package com.jd.paas.custom.common.enums;

/**
 * 体验口令发布状态枚举
 */
public enum ExperiencePasswordStatusEnum  implements CommonEnum {
    
    DISABLED(1, "禁用"),
    ENABLED(2, "启用"),
    DELETED(-1, "删除");
    
    private final int code;
    private final String desc;
    
    ExperiencePasswordStatusEnum(int code, String desc) {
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