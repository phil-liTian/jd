package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskRewardResultEnum;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class GetAvailableEnergyResponse {
    @ApiModelProperty(value = "任务明细ID，任务进度记录表唯一值")
    private String recordNo;

    @ApiModelProperty(value = "任务ID，绿能任务配置唯一值【HJTaskConfig.TaskNo】")
    private String taskNo;

    @ApiModelProperty(value = "任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务形式")
    private Integer taskForm;
    @ApiModelProperty(value = "任务形式描述")
    private String taskFormDes;

    @ApiModelProperty(value = "达成值")
    private String achievementValue;

    @ApiModelProperty(value = "能量值")
    private Integer energyValue;

    @ApiModelProperty(value = "发放结果")
    private Integer rewardResult;
    @ApiModelProperty(value = "发放结果")
    private String rewardResultDes;

    @ApiModelProperty(value = "能量待领取 过期时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime expirationTime;

    @ApiModelProperty(value = "系统时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime systemTime;


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
        if(taskForm != null){
            this.taskFormDes = TaskClassificationEnum.getDesc(taskForm);
        }
    }

    public String getTaskFormDes() {
        return taskFormDes;
    }

    public void setTaskFormDes(String taskFormDes) {
        this.taskFormDes = taskFormDes;
    }

    public String getAchievementValue() {
        return achievementValue;
    }

    public void setAchievementValue(String achievementValue) {
        this.achievementValue = achievementValue;
    }

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }

    public Integer getRewardResult() {
        return rewardResult;
    }

    public void setRewardResult(Integer rewardResult) {
        this.rewardResult = rewardResult;
        if(rewardResult != null){
            this.rewardResultDes = TaskRewardResultEnum.getDesc(rewardResult);
        }
    }

    public String getRewardResultDes() {
        return rewardResultDes;
    }

    public void setRewardResultDes(String rewardResultDes) {
        this.rewardResultDes = rewardResultDes;
    }

    public LocalDateTime getExpirationTime() {
        return expirationTime;
    }

    public void setExpirationTime(LocalDateTime expirationTime) {
        this.expirationTime = expirationTime;
    }

    public LocalDateTime getSystemTime() {
        return systemTime;
    }

    public void setSystemTime(LocalDateTime systemTime) {
        this.systemTime = systemTime;
    }
}
