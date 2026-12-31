package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class TaskDetailResponse {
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
     * 任务审核周期 每月几号
     */
    @ApiModelProperty(value = "任务审核周期 每月几号")
    private Integer examineMonthDay;

    /**
     * 参与商家
     */
    @ApiModelProperty(value = "参与商家")
    private List<String> storeIds;

    /**
     * 推广话术设置
     */
    @ApiModelProperty(value = "推广话术设置")
    private String spreadSpeech;

    /**
     * 任务步骤说明
     */
    @ApiModelProperty(value = "任务步骤说明")
    private String taskStep;

    /**
     * 推广海报底图
     */
    @ApiModelProperty(value = "推广海报底图")
    private String posterUrl;

    /**
     * 任务启用状态
     */
    @ApiModelProperty(value = "任务启用状态")
    private Integer taskEnableStatus;
    /**
     * 任务完成数
     */
    @ApiModelProperty(value = "任务完成数")
    private  Long completedNum;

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

    public Integer getExamineMonthDay() {
        return examineMonthDay;
    }

    public void setExamineMonthDay(Integer examineMonthDay) {
        this.examineMonthDay = examineMonthDay;
    }

    public List<String> getStoreIds() {
        return storeIds;
    }

    public void setStoreIds(List<String> storeIds) {
        this.storeIds = storeIds;
    }

    public String getSpreadSpeech() {
        return spreadSpeech;
    }

    public void setSpreadSpeech(String spreadSpeech) {
        this.spreadSpeech = spreadSpeech;
    }

    public String getTaskStep() {
        return taskStep;
    }

    public void setTaskStep(String taskStep) {
        this.taskStep = taskStep;
    }

    public String getPosterUrl() {
        return posterUrl;
    }

    public void setPosterUrl(String posterUrl) {
        this.posterUrl = posterUrl;
    }

    public Integer getTaskEnableStatus() {
        return taskEnableStatus;
    }

    public void setTaskEnableStatus(Integer taskEnableStatus) {
        this.taskEnableStatus = taskEnableStatus;
    }
}
