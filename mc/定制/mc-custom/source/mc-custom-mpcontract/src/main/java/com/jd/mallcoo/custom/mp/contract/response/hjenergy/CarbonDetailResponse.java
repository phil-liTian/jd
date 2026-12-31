package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.hj.CarbonDetailStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class CarbonDetailResponse extends BaseDto {

    @ApiModelProperty(value = "碳明细ID，碳明细表唯一值")
    @ExcelProperty("碳明细ID")
    private String carbonNo;

    @ApiModelProperty(value = "任务ID，绿能任务配置唯一值【HJTaskConfig.TaskNo】")
    @ExcelProperty("任务ID")
    private String taskNo;

    @ApiModelProperty(value = "任务名称，当使用绿色能量换取碳值时，以发生动作记录为任务名称即记为“兑换树苗”")
    @ExcelProperty("任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务明细ID，任务进度记录表唯一值【HJTaskProgress.RecordNo】")
    @ExcelProperty("任务明细ID")
    private String taskRecordNo;

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "任务形式")
    @ExcelIgnore
    private Integer taskForm;

    @ApiModelProperty(value = "任务形式描述")
    @ExcelProperty("任务形式描述")
    private String taskFormDes;

    @ApiModelProperty(value = "达成值")
    @ExcelProperty("达成值")
    private Integer achievementValue;

    @ApiModelProperty(value = "碳值：单位kg")
    @ExcelProperty("碳值")
    private Double carbonValue;

    @ApiModelProperty(value = "发放状态，CarbonDetailStatusEnum")
    @ExcelIgnore
    private Integer grantStatus;

    @ApiModelProperty(value = "发放状态描述")
    @ExcelProperty("发放状态描述")
    private String grantStatusDes;


    @ExcelProperty(value = "创建时间")
    private String createTimeStr;

    @ExcelProperty(value = "更新时间")
    private String updateTimeStr;


    /**
     * 兑换时间
     */
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeTime;
    @ExcelProperty(value = "兑换碳时间")
    private String exchangeTimeStr;

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
        if(exchangeTime != null){
            this.exchangeTimeStr = exchangeTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getExchangeTimeStr() {
        return exchangeTimeStr;
    }

    public void setExchangeTimeStr(String exchangeTimeStr) {
        this.exchangeTimeStr = exchangeTimeStr;
    }

    @Override
    public void setCreateTime(LocalDateTime createTime) {
        super.setCreateTime(createTime);
        if(createTime != null){
            this.createTimeStr = createTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    @Override
    public void setUpdateTime(LocalDateTime updateTime) {
        super.setUpdateTime(updateTime);
        if(updateTime != null){
            this.updateTimeStr = updateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getCarbonNo() {
        return carbonNo;
    }

    public void setCarbonNo(String carbonNo) {
        this.carbonNo = carbonNo;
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

    public String getTaskRecordNo() {
        return taskRecordNo;
    }

    public void setTaskRecordNo(String taskRecordNo) {
        this.taskRecordNo = taskRecordNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getTaskForm() {
        return taskForm;
    }

    public void setTaskForm(Integer taskForm) {
        this.taskForm = taskForm;
        if(taskForm != null){
            this.taskFormDes = TaskFormEnum.getDesc(taskForm);
        }
    }

    public String getTaskFormDes() {
        return taskFormDes;
    }

    public void setTaskFormDes(String taskFormDes) {
        this.taskFormDes = taskFormDes;
    }

    public Integer getAchievementValue() {
        return achievementValue;
    }

    public void setAchievementValue(Integer achievementValue) {
        this.achievementValue = achievementValue;
    }

    public Double getCarbonValue() {
        return carbonValue;
    }

    public void setCarbonValue(Double carbonValue) {
        this.carbonValue = carbonValue;
    }

    public Integer getGrantStatus() {
        return grantStatus;
    }

    public void setGrantStatus(Integer grantStatus) {
        this.grantStatus = grantStatus;
        if(grantStatus != null){
            this.grantStatusDes = CarbonDetailStatusEnum.getDesc(grantStatus);
        }
    }

    public String getGrantStatusDes() {
        return grantStatusDes;
    }

    public void setGrantStatusDes(String grantStatusDes) {
        this.grantStatusDes = grantStatusDes;
    }
}
