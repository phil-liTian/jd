package com.jd.mallcoo.custom.common.enums.hj.enums;

/**
 * 场次类型枚举
 */
public enum SessionType {

    None(0, "无"),
    /**
     * 工作日
     */
    WORKDAY(1, "工作日"),
    
    /**
     * 节假日
     */
    HOLIDAY(2, "节假日"),

    /**
     * 自定义时段
     */
    CUSTOM_DAY(3, "自定义时段");

    private final int code;
    private final String desc;

    SessionType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static SessionType getByCode(int code) {
        for (SessionType type : SessionType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}