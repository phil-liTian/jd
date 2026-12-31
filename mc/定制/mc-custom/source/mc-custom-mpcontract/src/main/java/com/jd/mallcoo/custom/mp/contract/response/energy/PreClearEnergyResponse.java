package com.jd.mallcoo.custom.mp.contract.response.energy;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 绿能预清零任务响应
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@ApiModel("绿能预清零任务响应")
public class PreClearEnergyResponse {

    @ApiModelProperty("任务ID")
    private String taskId;

    @ApiModelProperty("任务状态：RUNNING-运行中, COMPLETED-已完成, FAILED-失败, STOPPED-已停止")
    private String status;

    @ApiModelProperty("任务描述")
    private String message;

    @ApiModelProperty("清零年度")
    private Integer clearYear;

    @ApiModelProperty("清零周期")
    private String clearCycle;

    @ApiModelProperty("预计处理总数")
    private Long totalCount;

    @ApiModelProperty("已处理数量")
    private Long processedCount;

    @ApiModelProperty("成功处理数量")
    private Long successCount;

    @ApiModelProperty("失败处理数量")
    private Long failedCount;

    @ApiModelProperty("任务开始时间")
    private String startTime;

    @ApiModelProperty("任务结束时间")
    private String endTime;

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

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public String getClearCycle() {
        return clearCycle;
    }

    public void setClearCycle(String clearCycle) {
        this.clearCycle = clearCycle;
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

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }
}