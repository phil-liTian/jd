package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.hj.TaskAuditStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskRewardResultEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class TaskProgressResponse extends BaseDto {

    @ApiModelProperty(value = "任务明细ID，任务进度记录表唯一值")
    @ExcelProperty("任务明细ID")
    private String recordNo;

    @ApiModelProperty(value = "任务ID，绿能任务配置唯一值【HJTaskConfig.TaskNo】")
    @ExcelProperty("任务ID")
    private String taskNo;

    @ApiModelProperty(value = "任务名称")
    @ExcelProperty("任务名称")
    private String taskName;

    @ApiModelProperty(value = "任务形式")
    @ExcelIgnore
    private Integer taskForm;
    @ApiModelProperty(value = "任务形式描述")
    @ExcelProperty("任务形式描述")
    private String taskFormDes;

    @ApiModelProperty(value = "用户ID")
    @ExcelIgnore
    private Long userId;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;


    @ApiModelProperty(value = "达成值")
    @ExcelProperty("达成值")
    private String achievementValue;

    @ApiModelProperty(value = "能量值")
    @ExcelIgnore
    private Integer energyValue;

    @ApiModelProperty(value = "碳值：单位kg")
    @ExcelIgnore
    private Integer carbonValue;

    @ApiModelProperty(value = "审核状态")
    @ExcelIgnore
    private Integer auditStatus;
    @ApiModelProperty(value = "审核状态")
    @ExcelProperty("审核状态")
    private String auditStatusDes;

    @ApiModelProperty(value = "发放结果")
    @ExcelIgnore
    private Integer rewardResult;
    @ApiModelProperty(value = "发放结果")
    @ExcelProperty("发放结果")
    private String rewardResultDes;

    /**
     * 金额
     * 当任务分类为“绿色消费”时，金额必填
     */
    @ApiModelProperty(value = "金额")
    @ExcelProperty("金额")
    private BigDecimal consumptionAmount;

    @ApiModelProperty(value = "原因")
    @ExcelProperty("原因")
    private String reason;

    @ApiModelProperty(value = "审核人ID")
    @ExcelProperty("审核人ID")
    private long auditorID;

    @ApiModelProperty(value = "审核人")
    @ExcelProperty("审核人")
    private String auditor;

    @ApiModelProperty(value = "审核时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime auditTime;

    @ExcelProperty("审核时间")
    private String auditTimeStr;

    @ApiModelProperty(value = "状态更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime statusUpdateTime;

    @ExcelIgnore
    private String statusUpdateTimeStr;

    @ExcelProperty("创建时间")
    private String createTimeStr;

    @ExcelProperty("更新时间")
    private String updateTimeStr;


    @Override
    public void setCreateTime(LocalDateTime createTime){
        if(createTime != null){
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        }
        super.setCreateTime(createTime);
    }

    @Override
    public void setUpdateTime(LocalDateTime updateTime){
        if(updateTime != null){
            this.updateTimeStr = DateTimeUtil.getLocalDateTimeToStr(updateTime,"");
        }
        super.setUpdateTime(updateTime);
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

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

    public Integer getCarbonValue() {
        return carbonValue;
    }

    public void setCarbonValue(Integer carbonValue) {
        this.carbonValue = carbonValue;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
        if(auditStatus != null){
            this.auditStatusDes = TaskAuditStatusEnum.getDesc(auditStatus);
        }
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

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public long getAuditorID() {
        return auditorID;
    }

    public void setAuditorID(long auditorID) {
        this.auditorID = auditorID;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public String getAuditStatusDes() {
        return auditStatusDes;
    }

    public void setAuditStatusDes(String auditStatusDes) {
        this.auditStatusDes = auditStatusDes;
    }

    public String getRewardResultDes() {
        return rewardResultDes;
    }

    public void setRewardResultDes(String rewardResultDes) {
        this.rewardResultDes = rewardResultDes;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public LocalDateTime getStatusUpdateTime() {
        return statusUpdateTime;
    }

    public void setStatusUpdateTime(LocalDateTime statusUpdateTime) {
        this.statusUpdateTime = statusUpdateTime;
        if(statusUpdateTime != null){
            this.statusUpdateTimeStr = DateTimeUtil.getLocalDateTimeToStr(statusUpdateTime,null);
        }
    }

    public String getStatusUpdateTimeStr() {
        return statusUpdateTimeStr;
    }

    public void setStatusUpdateTimeStr(String statusUpdateTimeStr) {
        this.statusUpdateTimeStr = statusUpdateTimeStr;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
        if(auditTime != null){
            this.auditTimeStr = DateTimeUtil.getLocalDateTimeToStr(auditTime,null);
        }
    }

    public String getAuditTimeStr() {
        return auditTimeStr;
    }

    public void setAuditTimeStr(String auditTimeStr) {
        this.auditTimeStr = auditTimeStr;
    }
}
