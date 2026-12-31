package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/28
 * @description：
 */
public class QryTaskInfoDetailRes extends BaseDto {

    /**
     * 用户姓名
     */
    @ApiModelProperty(value = "用户姓名")
    private String userName;

    /**
     * 商家名称
     */
    @ApiModelProperty(value = "所属商家")
    private String storeName;

    /**
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID")
    private Long storeId;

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
     * 任务编号
     */
    @ApiModelProperty(value = "任务编号")
    private Long taskId;

    /**
     * 任务审核开始时间
     */
    @ApiModelProperty(value = "任务审核开始时间")
    private LocalDateTime taskExamineStartTime;

    /**
     * 任务审核结束时间
     */
    @ApiModelProperty(value = "任务审核结束时间")
    private LocalDateTime taskExamineEndTime;

    @ApiModelProperty(value = "任务审核时间")
    private String taskExamineTime;
    /**
     * 账期
     */
    @ApiModelProperty(value = "账期")
    private String taskImplement;

    /**
     * 客户昵称
     */
    @ApiModelProperty(value = "客户昵称")
    private String customerNickName;

    /**
     * UID
     */
    @ApiModelProperty(value = "UID")
    private Long uId;

    /**
     * 联系方式
     */
    @ApiModelProperty(value = "联系方式")
    private String phone;

    /**
     * 任务完成结点
     */
    @ApiModelProperty(value = "任务完成结点")
    private Integer taskFinishNode;

    /**
     * 任务完成结点名称
     */
    @ApiModelProperty(value = "任务完成结点名称")
    private String taskFinishNodeName;

    /**
     * 任务完成时间
     */
    @ApiModelProperty(value = "任务完成时间")
    private LocalDateTime taskFinishTime;

    /**
     * 奖励金额（元）
     */
    @ApiModelProperty(value = "奖励金额（元）")
    private Double rewardAmount;

    /**
     * 奖励金额（金币）
     */
    @ApiModelProperty(value = "奖励金额（金币）")
    private Long rewardGoldCoins;

    /**
     * 审批结果
     */
    @ApiModelProperty(value = "审批结果")
    private Integer examineResult;

    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因")
    private String rejectReason;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public LocalDateTime getTaskExamineStartTime() {
        return taskExamineStartTime;
    }

    public void setTaskExamineStartTime(LocalDateTime taskExamineStartTime) {
        this.taskExamineStartTime = taskExamineStartTime;
    }

    public LocalDateTime getTaskExamineEndTime() {
        return taskExamineEndTime;
    }

    public void setTaskExamineEndTime(LocalDateTime taskExamineEndTime) {
        this.taskExamineEndTime = taskExamineEndTime;
    }

    public String getTaskExamineTime() {
        return taskExamineTime;
    }

    public void setTaskExamineTime(String taskExamineTime) {
        this.taskExamineTime = taskExamineTime;
    }

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public String getCustomerNickName() {
        return customerNickName;
    }

    public void setCustomerNickName(String customerNickName) {
        this.customerNickName = customerNickName;
    }

    public Long getuId() {
        return uId;
    }

    public void setuId(Long uId) {
        this.uId = uId;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public Integer getTaskFinishNode() {
        return taskFinishNode;
    }

    public void setTaskFinishNode(Integer taskFinishNode) {
        this.taskFinishNode = taskFinishNode;
    }

    public String getTaskFinishNodeName() {
        return taskFinishNodeName;
    }

    public void setTaskFinishNodeName(String taskFinishNodeName) {
        this.taskFinishNodeName = taskFinishNodeName;
    }

    public LocalDateTime getTaskFinishTime() {
        return taskFinishTime;
    }

    public void setTaskFinishTime(LocalDateTime taskFinishTime) {
        this.taskFinishTime = taskFinishTime;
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

    public Integer getExamineResult() {
        return examineResult;
    }

    public void setExamineResult(Integer examineResult) {
        this.examineResult = examineResult;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
    }
}
