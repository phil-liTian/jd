package com.jd.mallcoo.custom.common.enums.ifs;

/**
 * 小票积分统计类型枚举
 */
public enum ReceiptStatisticsTypeEnum {
    
    /**
     * 日统计
     */
    DAILY(1, "日统计"),
    
    /**
     * 周统计
     */
    WEEKLY(2, "周统计"),
    
    /**
     * 月统计
     */
    MONTHLY(3, "月统计"),
    
    /**
     * 季度统计
     */
    QUARTERLY(4, "季度统计"),
    
    /**
     * 年统计
     */
    YEARLY(5, "年统计"),
    
    /**
     * 活动期间统计
     */
    ACTIVITY_PERIOD(6, "活动期间统计");
    
    private final Integer code;
    private final String desc;
    
    ReceiptStatisticsTypeEnum(Integer code, String desc) {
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
    public static ReceiptStatisticsTypeEnum getByCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (ReceiptStatisticsTypeEnum typeEnum : values()) {
            if (typeEnum.getCode().equals(code)) {
                return typeEnum;
            }
        }
        return null;
    }
}