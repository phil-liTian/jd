package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 更新绿能清零规则请求
 * 规则：每年【清零月/日】00:00:00 清除去年【获取截止月/日】00:00:00 之前的绿能
 */
public class UpdateClearRuleRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "是否启用清零规则")
    private Boolean enabled;

    @ApiModelProperty(value = "清零执行月份（1-12）")
    private Integer clearMonth;

    @ApiModelProperty(value = "清零执行日（1-31）")
    private Integer clearDay;

    @ApiModelProperty(value = "被清零绿能获取截止月份（去年，1-12）")
    private Integer energyEndMonth;

    @ApiModelProperty(value = "被清零绿能获取截止日（去年，1-31）")
    private Integer energyEndDay;

    @ApiModelProperty(value = "被清零绿能获取截止年相对清零执行年的偏移（0=当年，1=去年，2=前年）")
    private Integer energyYearType;

    @ApiModelProperty(value = "是否开启清零前提醒消息（总开关）")
    private Boolean remindEnabled;

    @ApiModelProperty(value = "清零前提醒规则列表")
    private List<EnergyClearReminderDto> clearReminders;

    @ApiModelProperty(value = "是否开启清零后通知")
    private Boolean clearedNoticeEnabled;

    @ApiModelProperty(value = "清零后通知时间点（HH:mm:ss）")
    private String clearedNoticeTime;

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

    public List<EnergyClearReminderDto> getClearReminders() {
        return clearReminders;
    }

    public void setClearReminders(List<EnergyClearReminderDto> clearReminders) {
        this.clearReminders = clearReminders;
    }

    public Boolean getRemindEnabled() {
        return remindEnabled;
    }

    public void setRemindEnabled(Boolean remindEnabled) {
        this.remindEnabled = remindEnabled;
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
}
