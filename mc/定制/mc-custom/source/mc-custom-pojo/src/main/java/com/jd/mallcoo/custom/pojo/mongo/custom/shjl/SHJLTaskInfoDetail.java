package com.jd.mallcoo.custom.pojo.mongo.custom.shjl;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/2/21
 * @description：商户激励任务参与详情类（最底层）
 */
@Document(collection = "SHJLTaskInfoDetail")
public class SHJLTaskInfoDetail extends BaseMallIdEntity {

    @Field(value = "UserId")
    private Long userId;

    /**
     * 用户姓名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 商家名称
     */
    @Field(value = "StoreName")
    private String storeName;

    /**
     * 商家ID
     */
    @Field(value = "StoreId")
    private Long storeId;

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
     * 任务编号
     */
    @Field(value = "TaskId")
    private Long taskId;

    /**
     * 任务审核开始时间
     */
    @Field(value = "TaskExamineStartTime")
    private LocalDateTime taskExamineStartTime;

    /**
     * 任务审核结束时间
     */
    @Field(value = "TaskExamineEndTime")
    private LocalDateTime taskExamineEndTime;
    /**
     * 账期
     */
    @Field(value = "TaskImplement")
    private String taskImplement;

    /**
     * 客户昵称
     */
    @Field(value = "CustomerNickName")
    private String customerNickName;

    /**
     * UID
     */
    @Field(value = "UId")
    private Long uId;

    /**
     * 联系方式
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 任务完成结点
     */
    @Field(value = "TaskFinishNode")
    private Integer taskFinishNode;

    /**
     * 任务完成结点名称
     */
    @Field(value = "TaskFinishNodeName")
    private String taskFinishNodeName;

    /**
     * 任务完成时间
     */
    @Field(value = "TaskFinishTime")
    private LocalDateTime taskFinishTime;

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
     * 数据是否导入到另外两张表
     */
    @Field(value = "dataIsImport")
    private Boolean dataIsImport;
    /**
     * 审核状态
     */
    @Field(value = "ExamineStatus")
    private Integer examineStatus;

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

    /**
     * 附加参数
     */
    @Field(value = "ExtData")
    private String extData;

    public String getExtData() {
        return extData;
    }

    public void setExtData(String extData) {
        this.extData = extData;
    }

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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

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
    public LocalDate getTaskFinishDate(){
        return taskFinishTime.toLocalDate();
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

    public Boolean getDataIsImport() {
        return dataIsImport;
    }

    public void setDataIsImport(Boolean dataIsImport) {
        this.dataIsImport = dataIsImport;
    }
}
