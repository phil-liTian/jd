package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 绿能清零前提醒项配置
 * 支持配置多条提醒规则（如提前7天、提前1天各提醒一次）
 */
public class EnergyClearReminderModel implements Serializable {

    public EnergyClearReminderModel() {
    }

    /**
     * 提前天数
     * 相对清零执行日，提前 N 天进行提醒，取值范围 1~364。
     * 不允许为 0：清零当天提醒会与清零执行任务同日运行，若执行早于提醒时间，
     * 台账已置为已清零，提醒任务查不到待清零记录，将永远推不出去。
     * 不允许为 365：提醒日会回落到上一年清零日当天，clearYear 归属上一年度周期，该条提醒永远命中不到。
     */
    @Field(value = "AdvanceDays")
    private Integer advanceDays;

    /**
     * 提醒时间点（HH:mm:ss）
     * 当天发送提醒的具体时间，如 "10:00:00"
     */
    @Field(value = "RemindTime")
    private String remindTime;

    public Integer getAdvanceDays() {
        return advanceDays;
    }

    public void setAdvanceDays(Integer advanceDays) {
        this.advanceDays = advanceDays;
    }

    public String getRemindTime() {
        return remindTime;
    }

    public void setRemindTime(String remindTime) {
        this.remindTime = remindTime;
    }
}
