package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励任务列表（人层面）实体类（第二层）
 */
@Document(collection = "SHJLTaskInfoToPeople")
public class SHJLTaskInfoToPeople extends BaseMallIdEntity {

    /**
     * 店员ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 店员姓名
     */
    @Field(value = "ClerkName")
    private String clerkName;

    /**
     * 所属商家名称
     */
    @Field(value = "StoreName")
    private String storeName;

    /**
     * 商家ID
     */
    @Field(value = "StoreId")
    private Long storeId;

    /**
     * 任务id
     */
    @Field(value = "TaskId")
    private Long taskId;

    /**
     * 任务名称类型
     */
    @Field(value = "TaskNameType")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @Field(value = "TaskName")
    private String taskName;

    /**
     * 任务执行开始时间（根据每月审核日分）
     */
    @Field(value = "TaskImplementStartTime")
    private LocalDateTime taskImplementStartTime;

    /**
     * 任务执行结束时间（根据每月审核日分）
     */
    @Field(value = "TaskImplementEndTime")
    private LocalDateTime taskImplementEndTime;
    /**
     * 账期
     */
    @Field(value = "TaskImplement")
    private String taskImplement;

    /**
     * 任务完成数
     */
    @Field(value = "FinishCount")
    private Long finishCount;

    /**
     * 奖励金额（元）
     */
    @Field(value = "RewardAmount")
    private Double rewardAmount;

    /**
     * 奖励金额（金币）
     */
    @Field(value = "RewardGoldCoins")
    private Long rewardGoldCoins;

    /**
     * 审核状态
     */
    @Field(value = "ExamineStatus")
    private Integer examineStatus;

    /**
     * 审核人员
     */
    @Field(value = "ExamineName")
    private String examineName;

    /**
     * 审核时间
     */
    @Field(value = "ExamineTime")
    private LocalDateTime examineTime;

    /**
     * 结算状态
     */
    @Field(value = "SettlementStatus")
    private Integer settlementStatus;

    /**
     * 结算人员
     */
    @Field(value = "SettlementName")
    private String settlementName;

    /**
     * 结算时间
     */
    @Field(value = "SettlementTime")
    private LocalDateTime settlementTime;

    /**
     * 审批结果
     */
    @Field(value = "ExamineResult")
    private Integer examineResult;

    /**
     * 审批原因
     */
    @Field(value = "ExamineReason")
    private String examineReason;

    @Field(value = "DataIsShow")
    private Boolean dataIsShow;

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

    public Boolean getDataIsShow() {
        return dataIsShow;
    }

    public void setDataIsShow(Boolean dataIsShow) {
        this.dataIsShow = dataIsShow;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public Long getStoreId() {
        return storeId;
    }

    public void setStoreId(Long storeId) {
        this.storeId = storeId;
    }

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
    }

    public Integer getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(Integer settlementStatus) {
        this.settlementStatus = settlementStatus;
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

    public Long getRewardGoldCoins() {
        return rewardGoldCoins;
    }

    public void setRewardGoldCoins(Long rewardGoldCoins) {
        this.rewardGoldCoins = rewardGoldCoins;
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

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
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
