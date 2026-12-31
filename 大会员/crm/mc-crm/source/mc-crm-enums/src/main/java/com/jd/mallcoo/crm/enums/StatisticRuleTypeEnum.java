package com.jd.mallcoo.crm.enums;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * 规则层级,1:代表商场，2:代表业态，3代表商户
 */
public enum StatisticRuleTypeEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),

    /**
     * 年统计
     */
    PROJECT(1, "商场"),
    /**
     * 月统计
     */
    CATEGORY(2, "业态"),

    /**
     * 日统计
     */
    SHOP(3, "商户");

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    private static final StatisticRuleTypeEnum[] VALUES = StatisticRuleTypeEnum.values();

    public static StatisticRuleTypeEnum getEnum(int code) {
        for (StatisticRuleTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }

    StatisticRuleTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    /**
     * 构建积分变更记录列表、超上限积分记录列表筛选项 积分类型 数据源
     *
     * @return
     */
    public static List<StatisticRuleTypeEnum> StatisticRuleTypeEnum() {
        List<StatisticRuleTypeEnum> list = new ArrayList<>(Arrays.asList(VALUES));
        list.remove(StatisticRuleTypeEnum.NONE);
        return list;
    }
}
