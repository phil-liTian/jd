package com.jd.mallcoo.crm.enums;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * 统计类型，1年统计，2月统计，3日统计
 */
public enum StatisticTypeEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),

    /**
     * 年统计
     */
    YEAR(1, "年统计"),
    /**
     * 月统计
     */
    MONTH(2, "月统计"),

    /**
     * 日统计
     */
    DAY(3, "日统计");

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    private static final StatisticTypeEnum[] VALUES = StatisticTypeEnum.values();

    public static StatisticTypeEnum getEnum(int code) {
        for (StatisticTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }

    StatisticTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    /**
     * 构建积分变更记录列表、超上限积分记录列表筛选项 积分类型 数据源
     *
     * @return
     */
    public static List<StatisticTypeEnum> StatisticTypeEnum() {
        List<StatisticTypeEnum> list = new ArrayList<>(Arrays.asList(VALUES));
        list.remove(StatisticTypeEnum.NONE);
        return list;
    }
}
