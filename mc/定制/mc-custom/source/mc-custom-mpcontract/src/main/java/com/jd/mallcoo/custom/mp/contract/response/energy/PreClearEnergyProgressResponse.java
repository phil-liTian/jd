package com.jd.mallcoo.custom.mp.contract.response.energy;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 绿能预清零任务进度响应
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@ApiModel("绿能预清零任务进度响应")
public class PreClearEnergyProgressResponse {

    @ApiModelProperty("任务ID")
    private String taskId;

    @ApiModelProperty("任务状态：RUNNING-运行中, COMPLETED-已完成, FAILED-失败, STOPPED-已停止")
    private String status;

    @ApiModelProperty("进度百分比 (0-100)")
    private Double progressPercent;

    @ApiModelProperty("当前处理步骤描述")
    private String currentStep;

    @ApiModelProperty("预计处理总数")
    private Long totalCount;

    @ApiModelProperty("已处理数量")
    private Long processedCount;

    @ApiModelProperty("成功处理数量")
    private Long successCount;

    @ApiModelProperty("失败处理数量")
    private Long failedCount;

    @ApiModelProperty("当前处理速度 (条/秒)")
    private Double processSpeed;

    @ApiModelProperty("预计剩余时间 (秒)")
    private Long estimatedRemainingTime;

    @ApiModelProperty("任务开始时间")
    private String startTime;

    @ApiModelProperty("最后更新时间")
    private String lastUpdateTime;

    @ApiModelProperty("错误信息")
    private String errorMessage;

    public String getTaskId() {
        return taskId;
    }

    public void setTaskId(String taskId) {
        this.taskId = taskId;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public Double getProgressPercent() {
        return progressPercent;
    }

    public void setProgressPercent(Double progressPercent) {
        this.progressPercent = progressPercent;
    }

    public String getCurrentStep() {
        return currentStep;
    }

    public void setCurrentStep(String currentStep) {
        this.currentStep = currentStep;
    }

    public Long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Long totalCount) {
        this.totalCount = totalCount;
    }

    public Long getProcessedCount() {
        return processedCount;
    }

    public void setProcessedCount(Long processedCount) {
        this.processedCount = processedCount;
    }

    public Long getSuccessCount() {
        return successCount;
    }

    public void setSuccessCount(Long successCount) {
        this.successCount = successCount;
    }

    public Long getFailedCount() {
        return failedCount;
    }

    public void setFailedCount(Long failedCount) {
        this.failedCount = failedCount;
    }

    public Double getProcessSpeed() {
        return processSpeed;
    }

    public void setProcessSpeed(Double processSpeed) {
        this.processSpeed = processSpeed;
    }

    public Long getEstimatedRemainingTime() {
        return estimatedRemainingTime;
    }

    public void setEstimatedRemainingTime(Long estimatedRemainingTime) {
        this.estimatedRemainingTime = estimatedRemainingTime;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getLastUpdateTime() {
        return lastUpdateTime;
    }

    public void setLastUpdateTime(String lastUpdateTime) {
        this.lastUpdateTime = lastUpdateTime;
    }

    public String getErrorMessage() {
        return errorMessage;
    }

    public void setErrorMessage(String errorMessage) {
        this.errorMessage = errorMessage;
    }
}