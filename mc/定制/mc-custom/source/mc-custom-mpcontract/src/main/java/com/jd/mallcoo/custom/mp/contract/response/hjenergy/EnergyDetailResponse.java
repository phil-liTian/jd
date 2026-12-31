package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class EnergyDetailResponse extends BaseDto {
    @ApiModelProperty(value = "绿能明细ID，绿能明细编号")
    @ExcelProperty("绿能明细编号")
    private String energyNo;

    @ApiModelProperty(value = "任务ID，绿能任务配置唯一值【HJTaskConfig.TaskNo】")
    @ExcelProperty("任务ID")
    private String taskNo;

    @ApiModelProperty(value = "任务名称，当发生扣减时，以发生动作记录为任务名称，兑换树苗、兑换积分、兑换碳、兑换礼品")
    @ExcelProperty("任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务分类，TaskClassificationEnum，当发生扣减时，任务分类记为兑换")
    @ExcelIgnore
    private Integer taskClassification;

    @ApiModelProperty(value = "任务分类描述")
    @ExcelProperty("任务分类描述")
    private String taskClassificationDes;

    @ApiModelProperty(value = "任务明细ID，任务进度记录表唯一值【HJTaskProgress.RecordNo】")
    @ExcelProperty("任务明细ID")
    private String taskRecordNo;

    @ApiModelProperty(value = "任务完成时间")
    @ExcelIgnore
    private LocalDateTime taskRecordTime;

    @ExcelProperty("任务完成时间")
    private String taskRecordTimeStr;

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "能量值")
    @ExcelProperty("能量值")
    private Integer energyValue;

    @ExcelProperty(value = "创建时间")
    private String createTimeStr;

    @ExcelProperty(value = "更新时间")
    private String updateTimeStr;

    @ExcelProperty(value = "操作人账号")
    private Long creatorId;

    @ExcelProperty(value = "操作人用户名")
    private String creator;

    /**
     * 手动调整 原因
     * 美胜增减积分 - 备注
     */
    @ApiModelProperty(value = "原因备注")
    @ExcelProperty(value = "原因备注")
    private String reason;

    /**
     * 能量 收集时间
     */
    @ApiModelProperty(value = "收集时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime collectTime;
    @ExcelProperty(value = "收集时间")
    private String collectTimeStr;

    public LocalDateTime getCollectTime() {
        return collectTime;
    }

    public void setCollectTime(LocalDateTime collectTime) {
        this.collectTime = collectTime;
        if(collectTime != null){
            this.collectTimeStr = collectTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getCollectTimeStr() {
        return collectTimeStr;
    }

    public void setCollectTimeStr(String collectTimeStr) {
        this.collectTimeStr = collectTimeStr;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    @Override
    public Long getCreatorId() {
        return creatorId;
    }

    @Override
    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
    }

    @Override
    public String getCreator() {
        return creator;
    }

    @Override
    public void setCreator(String creator) {
        this.creator = creator;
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

    public String getTaskRecordTimeStr() {
        return taskRecordTimeStr;
    }

    public void setTaskRecordTimeStr(String taskRecordTimeStr) {
        this.taskRecordTimeStr = taskRecordTimeStr;
    }

    public LocalDateTime getTaskRecordTime() {
        return taskRecordTime;
    }

    public void setTaskRecordTime(LocalDateTime taskRecordTime) {
        this.taskRecordTime = taskRecordTime;
        if(taskRecordTime != null){
            this.taskRecordTimeStr = taskRecordTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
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

    public String getEnergyNo() {
        return energyNo;
    }

    public void setEnergyNo(String energyNo) {
        this.energyNo = energyNo;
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

    public Integer getTaskClassification() {
        return taskClassification;
    }

    public void setTaskClassification(Integer taskClassification) {
        this.taskClassification = taskClassification;
        if(taskClassification != null){
            this.taskClassificationDes = TaskClassificationEnum.getDesc(taskClassification);
        }
    }

    public String getTaskClassificationDes() {
        return taskClassificationDes;
    }

    public void setTaskClassificationDes(String taskClassificationDes) {
        this.taskClassificationDes = taskClassificationDes;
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

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }


}
