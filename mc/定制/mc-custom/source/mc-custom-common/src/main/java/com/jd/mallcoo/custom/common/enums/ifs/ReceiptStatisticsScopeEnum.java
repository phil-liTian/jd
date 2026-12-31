package com.jd.mallcoo.custom.common.enums.ifs;

/**
 * 小票积分统计范围枚举
 */
public enum ReceiptStatisticsScopeEnum {
    
    /**
     * 全局统计（不限活动）
     */
    GLOBAL(1, "全局统计"),
    
    /**
     * 单活动统计
     */
    SINGLE_ACTIVITY(2, "单活动统计");
    
    private final Integer code;
    private final String desc;
    
    ReceiptStatisticsScopeEnum(Integer code, String desc) {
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
    public static ReceiptStatisticsScopeEnum getByCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (ReceiptStatisticsScopeEnum scopeEnum : values()) {
            if (scopeEnum.getCode().equals(code)) {
                return scopeEnum;
            }
        }
        return null;
    }
}