package com.jd.mallcoo.crm.enums;

/**
 * @author zhongjianxian
 * @date 2021-01-05
 */
public enum RiskUserActionTypeEnum {
    /**
     * 开卡
     */
    OPEN_CARD(1,"开卡"),
    /**
     * 消费积分
     */
    CONSUME_BONUS(2,"消费积分"),
    /**
     * 增加积分（其他）
     */
    ADD_BONUS(3,"增加积分（其他）"),
    /**
     * 使用积分
     */
    USE_BONUS(4,"使用积分");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final RiskUserActionTypeEnum[] VALUES = RiskUserActionTypeEnum.values();

    RiskUserActionTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static RiskUserActionTypeEnum getEnum(int code) {
        for (RiskUserActionTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
