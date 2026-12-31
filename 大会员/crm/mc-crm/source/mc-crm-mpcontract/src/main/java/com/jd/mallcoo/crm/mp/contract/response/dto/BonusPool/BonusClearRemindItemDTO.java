package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value = "积分清零提醒子规则基本DTO")
public class BonusClearRemindItemDTO {
    public Integer getBonusClearDay() {
        return bonusClearDay;
    }

    public void setBonusClearDay(Integer bonusClearDay) {
        this.bonusClearDay = bonusClearDay;
    }

    public LocalDateTime getSendMsgTime() {
        return sendMsgTime;
    }

    public void setSendMsgTime(LocalDateTime sendMsgTime) {
        this.sendMsgTime = sendMsgTime;
    }

    /**
     * 预提醒提前天数
     */
    @ApiModelProperty(value = "预提醒提前天数")
    private Integer bonusClearDay;

    /**
     * 发送时间
     */
    @ApiModelProperty(value = "发送时间")
    private LocalDateTime sendMsgTime;
}
