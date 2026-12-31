package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

public class SettledListResponse {
    /**
     * 账期
     */
    @ApiModelProperty(value = "账期")
    private String taskImplement;
    /**
     * 完成任务数
     */
    @ApiModelProperty(value = "完成任务数")
    private Long finishCount;
    /**
     * 任务金币
     */
    @ApiModelProperty(value = "任务金币")
    private Long rewardGoldCoins;
    /**
     * 任务金额
     */
    @ApiModelProperty(value = "任务金额")
    private Double rewardAmount;

    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;
    /**
     * 审批结果
     */
    @ApiModelProperty(value = "审批结果")
    private Integer examineResult;
    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "审核状态")
    private String examineReason;

    public Integer getExamineResult() {
        return examineResult;
    }

    public void setExamineResult(Integer examineResult) {
        this.examineResult = examineResult;
    }

    public String getExamineReason() {
        return examineReason;
    }

    public void setExamineReason(String examineReason) {
        this.examineReason = examineReason;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public Long getFinishCount() {
        return finishCount;
    }

    public void setFinishCount(Long finishCount) {
        this.finishCount = finishCount;
    }

    public Long getRewardGoldCoins() {
        return rewardGoldCoins;
    }

    public void setRewardGoldCoins(Long rewardGoldCoins) {
        this.rewardGoldCoins = rewardGoldCoins;
    }

    public Double getRewardAmount() {
        return rewardAmount;
    }

    public void setRewardAmount(Double rewardAmount) {
        this.rewardAmount = rewardAmount;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }
}
