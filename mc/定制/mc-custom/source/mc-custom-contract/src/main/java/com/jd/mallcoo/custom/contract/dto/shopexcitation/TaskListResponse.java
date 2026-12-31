package com.jd.mallcoo.custom.contract.dto.shopexcitation;


import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class TaskListResponse {
    private Long id;

    /**
     * 任务名称类型
     */
    @ApiModelProperty(value = "任务名称类型")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 任务基本信息 json字符串  包括任务名称、奖励条件类型、奖励条件名称、任务单价、任务额度等
     * 根据任务名称类型 此字段信息不同
     */
    @ApiModelProperty(value = "任务基本信息")
    private String taskBaseInfo;

    /**
     * 任务周期开始时间
     */
    @ApiModelProperty(value = "任务周期开始时间")
    private LocalDateTime taskStartTime;

    /**
     * 任务周期结束时间
     */
    @ApiModelProperty(value = "任务周期结束时间")
    private LocalDateTime taskEndTime;

    /**
     * 任务完成数
     */
    @ApiModelProperty(value = "任务完成数")
    private  Long completedNum;

    /**
     * 任务启用状态
     */
    @ApiModelProperty(value = "任务启用状态")
    private Integer taskEnableStatus;

    /**
     * 任务启用状态
     */
    @ApiModelProperty(value = "任务状态")
    public Integer getTaskEnableStatus() {
        return taskEnableStatus;
    }

    public void setTaskEnableStatus(Integer taskEnableStatus) {
        this.taskEnableStatus = taskEnableStatus;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCompletedNum() {
        return completedNum;
    }

    public void setCompletedNum(Long completedNum) {
        this.completedNum = completedNum;
    }

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getTaskBaseInfo() {
        return taskBaseInfo;
    }

    public void setTaskBaseInfo(String taskBaseInfo) {
        this.taskBaseInfo = taskBaseInfo;
    }

    public LocalDateTime getTaskStartTime() {
        return taskStartTime;
    }

    public void setTaskStartTime(LocalDateTime taskStartTime) {
        this.taskStartTime = taskStartTime;
    }

    public LocalDateTime getTaskEndTime() {
        return taskEndTime;
    }

    public void setTaskEndTime(LocalDateTime taskEndTime) {
        this.taskEndTime = taskEndTime;
    }
}
