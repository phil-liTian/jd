package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import io.swagger.annotations.ApiModelProperty;

/**
 * 绿能清零前提醒项
 */
public class EnergyClearReminderDto {

    @ApiModelProperty(value = "提前天数（1~364，不支持清零当天提醒，也不支持满 365 天）")
    private Integer advanceDays;

    @ApiModelProperty(value = "提醒时间点（HH:mm:ss）")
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
