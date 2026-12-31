package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/28
 * @description：
 */
public class QryTaskInfoToPeopleRes extends BaseDto {

    /**
     * 店员ID
     */
    @ApiModelProperty(value = "店员ID")
    @ExcelAttribute(order = 1, headerName = "店员ID")
    private Long userId;

    /**
     * 店员姓名
     */
    @ApiModelProperty(value = "店员姓名")
    @ExcelAttribute(order = 2, headerName = "店员姓名")
    private String clerkName;

    /**
     * 所属商家名称
     */
    @ApiModelProperty(value = "所属商家名称")
    @ExcelAttribute(order = 3, headerName = "所属商家")
    private String storeName;

    /**
     * 任务id
     */
    @ApiModelProperty(value = "任务id")
    @ExcelAttribute(order = 4, headerName = "任务id")
    private Long taskId;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    @ExcelAttribute(order = 5, headerName = "任务名称")
    private String taskName;

    /**
     * 任务执行开始时间（根据每月审核日分）
     */
    @ApiModelProperty(value = "任务执行开始时间")
    private LocalDateTime taskImplementStartTime;

    /**
     * 任务执行结束时间（根据每月审核日分）
     */
    @ApiModelProperty(value = "任务执行结束时间")
    private LocalDateTime taskImplementEndTime;

    @ApiModelProperty(value = "任务执行时间")
    @ExcelAttribute(order = 6, headerName = "任务执行时间")
    private String taskImplementTime;

    /**
     * 任务完成数
     */
    @ApiModelProperty(value = "任务完成数")
    @ExcelAttribute(order = 7, headerName = "任务完成数（个）")
    private Long finishCount;

    /**
     * 奖励金额（元）
     */
    @ApiModelProperty(value = "奖励金额（元）")
    private Double rewardAmount;

    /**
     * 奖励金额（金币）
     */
    @ApiModelProperty(value = "奖励金额（金币）")
    @ExcelAttribute(order = 8, headerName = "任务奖励金额（金币）")
    private Long rewardGoldCoins;

    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;

    @ApiModelProperty(value = "审核状态字符串")
    @ExcelAttribute(order = 9, headerName = "状态")
    private String examineStatusStr;

    /**
     * 审批结果
     */
    @ApiModelProperty(value = "审批结果")
    @ExcelAttribute(order = 10, headerName = "审批结果")
    private String examineResultStr;

    /**
     * 审核人员
     */
    @ApiModelProperty(value = "审核人员")
    @ExcelAttribute(order = 11, headerName = "审核人员")
    private String examineName;

    /**
     * 审核时间
     */
    @ApiModelProperty(value = "审核时间")
    @ExcelAttribute(order = 12, headerName = "审核时间", dateTimeFormatString = DateTimeUtil.DATETIME_FORMAT)
    private LocalDateTime examineTime;

    /**
     * 结算状态
     */
    @ApiModelProperty(value = "结算状态")
    private Integer settlementStatus;

    @ApiModelProperty(value = "结算状态字符串")
    private String settlementStatusStr;

    /**
     * 结算人员
     */
    @ApiModelProperty(value = "结算人员")
    private String settlementName;

    /**
     * 结算时间
     */
    @ApiModelProperty(value = "结算时间")
    private LocalDateTime settlementTime;

    /**
     * 审批结果
     */
    @ApiModelProperty(value = "审批结果")
    private Integer examineResult;

    /**
     * 账期
     */
    @ApiModelProperty(value = "账期")
    private String taskImplement;

    public String getExamineResultStr() {
        return examineResultStr;
    }

    public void setExamineResultStr(String examineResultStr) {
        this.examineResultStr = examineResultStr;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public Integer getExamineResult() {
        return examineResult;
    }

    public void setExamineResult(Integer examineResult) {
        this.examineResult = examineResult;
    }

    public Integer getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(Integer settlementStatus) {
        this.settlementStatus = settlementStatus;
    }

    public String getSettlementStatusStr() {
        return settlementStatusStr;
    }

    public void setSettlementStatusStr(String settlementStatusStr) {
        this.settlementStatusStr = settlementStatusStr;
    }

    public String getSettlementName() {
        return settlementName;
    }

    public void setSettlementName(String settlementName) {
        this.settlementName = settlementName;
    }

    public LocalDateTime getSettlementTime() {
        return settlementTime;
    }

    public void setSettlementTime(LocalDateTime settlementTime) {
        this.settlementTime = settlementTime;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getClerkName() {
        return clerkName;
    }

    public void setClerkName(String clerkName) {
        this.clerkName = clerkName;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public LocalDateTime getTaskImplementStartTime() {
        return taskImplementStartTime;
    }

    public void setTaskImplementStartTime(LocalDateTime taskImplementStartTime) {
        this.taskImplementStartTime = taskImplementStartTime;
    }

    public LocalDateTime getTaskImplementEndTime() {
        return taskImplementEndTime;
    }

    public void setTaskImplementEndTime(LocalDateTime taskImplementEndTime) {
        this.taskImplementEndTime = taskImplementEndTime;
    }

    public String getTaskImplementTime() {
        return taskImplementTime;
    }

    public void setTaskImplementTime(String taskImplementTime) {
        this.taskImplementTime = taskImplementTime;
    }

    public Long getFinishCount() {
        return finishCount;
    }

    public void setFinishCount(Long finishCount) {
        this.finishCount = finishCount;
    }

    public Double getRewardAmount() {
        return rewardAmount;
    }

    public void setRewardAmount(Double rewardAmount) {
        this.rewardAmount = rewardAmount;
    }

    public Long getRewardGoldCoins() {
        return rewardGoldCoins;
    }

    public void setRewardGoldCoins(Long rewardGoldCoins) {
        this.rewardGoldCoins = rewardGoldCoins;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public String getExamineStatusStr() {
        return examineStatusStr;
    }

    public void setExamineStatusStr(String examineStatusStr) {
        this.examineStatusStr = examineStatusStr;
    }

    public String getExamineName() {
        return examineName;
    }

    public void setExamineName(String examineName) {
        this.examineName = examineName;
    }

    public LocalDateTime getExamineTime() {
        return examineTime;
    }

    public void setExamineTime(LocalDateTime examineTime) {
        this.examineTime = examineTime;
    }
}
