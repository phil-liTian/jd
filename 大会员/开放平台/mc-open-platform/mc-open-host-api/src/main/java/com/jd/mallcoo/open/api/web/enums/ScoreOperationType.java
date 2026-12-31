package com.jd.mallcoo.open.api.web.enums;

/**
 * 用户积分操作类型
 * 转换自 C# Mc.OpenPlatform.Enum.ScoreOperationType
 */
public enum ScoreOperationType {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    NONE(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 减少
     */
    SUBTRACT(1, "减少"),

    /**
     * 增加
     */
    PLUS(2, "增加");

    private final int value;
    private final String description;

    ScoreOperationType(int value, String description) {
        this.value = value;
        this.description = description;
    }

    public int getValue() {
        return value;
    }

    public String getDescription() {
        return description;
    }

    public static ScoreOperationType fromValue(Integer value) {
        if (value == null) {
            return NONE;
        }
        for (ScoreOperationType type : values()) {
            if (type.value == value) {
                return type;
            }
        }
        return NONE;
    }
}
