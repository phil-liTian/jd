package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.List;

/**
 * 绿能清零规则配置
 * 规则示例：每年的【清零执行月/日】【00:00:00】清除【去年】【绿能获取截止月/日】【00:00:00】之前的绿能
 * 待清零值算法：收入截止=去年获取截止日，支出截止=清零执行日
 */
public class EnergyClearRuleModel implements Serializable {

    public EnergyClearRuleModel() {
    }

    /**
     * 是否启用清零规则
     */
    @Field(value = "Enabled")
    private Boolean enabled;

    /**
     * 清零执行月份（1-12）
     * 每年该月该日 00:00:00 执行清零
     */
    @Field(value = "ClearMonth")
    private Integer clearMonth;

    /**
     * 清零执行日（1-31）
     */
    @Field(value = "ClearDay")
    private Integer clearDay;

    /**
     * 被清零绿能的获取截止月份（去年，1-12）
     * 统计去年该月该日 00:00:00 之前获取的绿能
     */
    @Field(value = "EnergyEndMonth")
    private Integer energyEndMonth;

    /**
     * 被清零绿能的获取截止日（去年，1-31）
     */
    @Field(value = "EnergyEndDay")
    private Integer energyEndDay;

    /**
     * 被清零绿能获取截止年偏移（0=当年，1=去年，2=前年）
     * 相对清零执行年的偏移，决定 EnergyEndMonth/EnergyEndDay 所在年份
     */
    @Field(value = "EnergyYearType")
    private Integer energyYearType;

    /**
     * 是否开启清零前提醒消息
     * 总开关：关闭后即使配置了提醒规则也不发送清零前提醒
     */
    @Field(value = "RemindEnabled")
    private Boolean remindEnabled;

    /**
     * 清零前提醒规则列表
     * 支持多次提醒（如提前7天、提前1天各一次）
     */
    @Field(value = "ClearReminders")
    private List<EnergyClearReminderModel> clearReminders;

    /**
     * 是否开启清零后通知
     */
    @Field(value = "ClearedNoticeEnabled")
    private Boolean clearedNoticeEnabled;

    /**
     * 清零后通知时间点（HH:mm:ss）
     */
    @Field(value = "ClearedNoticeTime")
    private String clearedNoticeTime;

    /**
     * C端提示起始时间（yyyy-MM-dd HH:mm:ss）
     * 自动计算的派生值：保存清零规则时由 clearReminders 中最大 advanceDays + remindTime 推算（即最早一次提醒时刻），
     * 无需运营手填。供 getClearTip 接口校验展示起点使用。
     */
    @Field(value = "TipStartTime")
    private String tipStartTime;

    public Boolean getEnabled() {
        return enabled;
    }

    public void setEnabled(Boolean enabled) {
        this.enabled = enabled;
    }

    public Integer getClearMonth() {
        return clearMonth;
    }

    public void setClearMonth(Integer clearMonth) {
        this.clearMonth = clearMonth;
    }

    public Integer getClearDay() {
        return clearDay;
    }

    public void setClearDay(Integer clearDay) {
        this.clearDay = clearDay;
    }

    public Integer getEnergyEndMonth() {
        return energyEndMonth;
    }

    public void setEnergyEndMonth(Integer energyEndMonth) {
        this.energyEndMonth = energyEndMonth;
    }

    public Integer getEnergyEndDay() {
        return energyEndDay;
    }

    public void setEnergyEndDay(Integer energyEndDay) {
        this.energyEndDay = energyEndDay;
    }

    public Integer getEnergyYearType() {
        return energyYearType;
    }

    public void setEnergyYearType(Integer energyYearType) {
        this.energyYearType = energyYearType;
    }

    public Boolean getRemindEnabled() {
        return remindEnabled;
    }

    public void setRemindEnabled(Boolean remindEnabled) {
        this.remindEnabled = remindEnabled;
    }

    public List<EnergyClearReminderModel> getClearReminders() {
        return clearReminders;
    }

    public void setClearReminders(List<EnergyClearReminderModel> clearReminders) {
        this.clearReminders = clearReminders;
    }

    public Boolean getClearedNoticeEnabled() {
        return clearedNoticeEnabled;
    }

    public void setClearedNoticeEnabled(Boolean clearedNoticeEnabled) {
        this.clearedNoticeEnabled = clearedNoticeEnabled;
    }

    public String getClearedNoticeTime() {
        return clearedNoticeTime;
    }

    public void setClearedNoticeTime(String clearedNoticeTime) {
        this.clearedNoticeTime = clearedNoticeTime;
    }

    public String getTipStartTime() {
        return tipStartTime;
    }

    public void setTipStartTime(String tipStartTime) {
        this.tipStartTime = tipStartTime;
    }
}
