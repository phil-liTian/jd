package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 异常积分规则类型
 *
 * @author yuanchengman
 * @date 2020-12-16
 */
public enum RuleTypeEnum implements CommonEnum {

    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 单笔消费金额
     */
    AMOUNT(1, "单笔消费金额"),
    /**
     * 单笔积分
     */
    BONUS(2, "单笔积分"),
    /**
     * 疑似重复积分
     */
    DUPLICATE_BONUS(3, "疑似重复积分");

    private final int code;
    private final String desc;

    RuleTypeEnum(int code, String desc) {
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
