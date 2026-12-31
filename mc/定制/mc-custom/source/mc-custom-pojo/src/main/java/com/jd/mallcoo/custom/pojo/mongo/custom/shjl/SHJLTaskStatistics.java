package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励任务统计实体类
 */
@Document(collection = "SHJLTaskStatistics")
public class SHJLTaskStatistics extends BaseMallIdEntity {

    /**
     * 用户ID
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
     * 任务ID
     */
    @Field(value = "TaskId")
    private Long taskId;

    /**
     * 任务类型
     */
    @Field(value = "TaskNameType")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @Field(value = "TaskName")
    private String taskName;

    /**
     * 任务周期开始时间
     */
    @Field(value = "TaskStartTime")
    private LocalDateTime taskStartTime;

    /**
     * 任务周期结束时间
     */
    @Field(value = "TaskEndTime")
    private LocalDateTime taskEndTime;


    /**
     * 任务状态
     */
    @Field(value = "TaskStatus")
    private Integer taskStatus;

    /**
     * 任务完成数
     */
    @Field(value = "TaskFinishCount")
    private Long taskFinishCount;

    /**
     * 奖励金额
     */
    @Field(value = "RewardAmount")
    private Double rewardAmount;

    /**
     * 奖励金额（金币）
     */
    @Field(value = "RewardGoldCoins")
    private Long rewardGoldCoins;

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

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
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

    public String getTaskName() {
        return taskName;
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

    public Integer getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(Integer taskStatus) {
        this.taskStatus = taskStatus;
    }

    public Long getTaskFinishCount() {
        return taskFinishCount;
    }

    public void setTaskFinishCount(Long taskFinishCount) {
        this.taskFinishCount = taskFinishCount;
    }

    public Double getRewardAmount() {
        return rewardAmount;
    }

    public void setRewardAmount(Double rewardAmount) {
        this.rewardAmount = rewardAmount;
    }
}
