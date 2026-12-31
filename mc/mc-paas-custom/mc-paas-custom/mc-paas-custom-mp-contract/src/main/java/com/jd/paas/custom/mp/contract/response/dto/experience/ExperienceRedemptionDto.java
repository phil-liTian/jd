package com.jd.paas.custom.mp.contract.response.dto.experience;

import com.alibaba.excel.annotation.ExcelProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 兑换码DTO
 */
public class ExperienceRedemptionDto {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    @ExcelProperty("活动ID")
    private Long activityId;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    @ExcelProperty("活动名称")
    private String activityName;

    /**
     * 兑换码
     */
    @ApiModelProperty(value = "兑换码")
    @ExcelProperty("兑换码")
    private String redemptionCode;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getRedemptionCode() {
        return redemptionCode;
    }

    public void setRedemptionCode(String redemptionCode) {
        this.redemptionCode = redemptionCode;
    }
}