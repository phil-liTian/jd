package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.CardTypeDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Author penghaiqing3
 * @Date 2026/1/20 11:18
 * @Desc TODO
 */
public class SupportCardLevelDto extends CardTypeDto {
    @ApiModelProperty(value = "提前预约免费次数/月")
    private Integer advanceReservationFreeCount;

    @ApiModelProperty(value = "超出后需支付积分/次")
    private Integer exceedPointsPerTime;

    @ApiModelProperty(value = "临时入场免费次数/月")
    private Integer tempEntryFreeCount;

    @ApiModelProperty(value = "超出后提示文案")
    private String exceedPromptText;


    public Integer getAdvanceReservationFreeCount() {
        return advanceReservationFreeCount;
    }

    public void setAdvanceReservationFreeCount(Integer advanceReservationFreeCount) {
        this.advanceReservationFreeCount = advanceReservationFreeCount;
    }

    public Integer getExceedPointsPerTime() {
        return exceedPointsPerTime;
    }

    public void setExceedPointsPerTime(Integer exceedPointsPerTime) {
        this.exceedPointsPerTime = exceedPointsPerTime;
    }

    public Integer getTempEntryFreeCount() {
        return tempEntryFreeCount;
    }

    public void setTempEntryFreeCount(Integer tempEntryFreeCount) {
        this.tempEntryFreeCount = tempEntryFreeCount;
    }

    public String getExceedPromptText() {
        return exceedPromptText;
    }

    public void setExceedPromptText(String exceedPromptText) {
        this.exceedPromptText = exceedPromptText;
    }
}
