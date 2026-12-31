package com.jd.mallcoo.custom.common.enums.ifs;

/**
 * 使用范围枚举
 */
public enum UsageScopeEnum {
    
    /**
     * 全部礼宾台
     */
    ALL_CONCIERGE(1, "全部礼宾台"),
    
    /**
     * 指定礼宾台
     */
    SPECIFIC_CONCIERGE(2, "指定礼宾台");
    
    private final Integer code;
    private final String desc;
    
    UsageScopeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    public Integer getCode() {
        return code;
    }
    
    public String getDesc() {
        return desc;
    }
    
    /**
     * 根据code获取枚举
     */
    public static UsageScopeEnum getByCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (UsageScopeEnum scopeEnum : values()) {
            if (scopeEnum.getCode().equals(code)) {
                return scopeEnum;
            }
        }
        return null;
    }
}