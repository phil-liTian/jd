package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/28
 * @description：
 */
public class QryTaskStatisticsRes extends BaseDto {

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @ExcelAttribute(order = 1, headerName = "用户ID")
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
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID")
    private Long storeId;

    /**
     * 任务ID
     */
    @ApiModelProperty(value = "任务ID")
    @ExcelAttribute(order = 4, headerName = "任务ID")
    private Long taskId;

    /**
     * 任务类型
     */
    @ApiModelProperty(value = "任务类型")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    @ExcelAttribute(order = 5, headerName = "任务名称")
    private String taskName;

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

    @ApiModelProperty(value = "任务周期")
    @ExcelAttribute(order = 6, headerName = "任务周期")
    private String taskTime;

    /**
     * 任务状态
     */
    @ApiModelProperty(value = "任务状态")
    private Integer taskStatus;

    /**
     * 任务状态字符串
     */
    @ApiModelProperty(value = "任务状态字符串")
    @ExcelAttribute(order = 7, headerName = "任务状态")
    private String taskStatusStr;

    /**
     * 任务完成数
     */
    @ApiModelProperty(value = "任务完成数")
    @ExcelAttribute(order = 8, headerName = "任务完成数（个）")
    private Long taskFinishCount;

    /**
     * 奖励金额
     */
    @ApiModelProperty(value = "奖励金额")
    private Double rewardAmount;

    /**
     * 奖励金额（金币）
     */
    @ApiModelProperty(value = "奖励金额（金币）")
    @ExcelAttribute(order = 9, headerName = "奖励金额（金币）")
    private Long rewardGoldCoins;

    public String getTaskStatusStr() {
        return taskStatusStr;
    }

    public void setTaskStatusStr(String taskStatusStr) {
        this.taskStatusStr = taskStatusStr;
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

    public Long getStoreId() {
        return storeId;
    }

    public void setStoreId(Long storeId) {
        this.storeId = storeId;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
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

    public String getTaskTime() {
        return taskTime;
    }

    public void setTaskTime(String taskTime) {
        this.taskTime = taskTime;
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

    public Long getRewardGoldCoins() {
        return rewardGoldCoins;
    }

    public void setRewardGoldCoins(Long rewardGoldCoins) {
        this.rewardGoldCoins = rewardGoldCoins;
    }
}
