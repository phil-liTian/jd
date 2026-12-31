package com.jd.mallcoo.settlement.pojo.taskz;

import java.time.LocalDateTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 券明细结算信息补全任务表
 */
@Document(collection = "CouponInfoCompleteTask")
public class CouponInfoCompleteTask {

    /**
     * 主键ID
     */
    @Id
    private String id;

    /**
     * 结算状态（SettlementStatus 枚举类型）
     */
    @Field("SettlementStatus")
    private int settlementStatus;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券ID
     */
    @Field("CouponID")
    private long couponID;

    // 操作相关信息
    /**
     * 核销时间
     */
    @Field("OperatorTime")
    private LocalDateTime operatorTime;

    /**
     * 核销名称
     */
    @Field("OperatorName")
    private String operatorName;

    /**
     * 核销商户名称
     */
    @Field("OperatorShopName")
    private String operatorShopName;

    /**
     * 核销商户ID
     */
    @Field("OperatorShopID")
    private long operatorShopID;

    /**
     * 核销商场名称
     */
    @Field("OperatorMallName")
    private String operatorMallName;

    /**
     * 核销商场ID
     */
    @Field("OperatorMallID")
    private long operatorMallID;

    /**
     * 任务状态（TaskStatusEnum 枚举类型）
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 任务执行描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 任务下次执行时间
     */
    @Field("NextExecTime")
    private LocalDateTime nextExecTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters
    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public int getSettlementStatus() {
        return settlementStatus;
    }

    public void setSettlementStatus(int settlementStatus) {
        this.settlementStatus = settlementStatus;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getCouponID() {
        return this.couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }

    public LocalDateTime getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getOperatorShopName() {
        return operatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.operatorShopName = operatorShopName;
    }

    public long getOperatorShopID() {
        return this.operatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        this.operatorShopID = operatorShopID;
    }

    public String getOperatorMallName() {
        return operatorMallName;
    }

    public void setOperatorMallName(String operatorMallName) {
        this.operatorMallName = operatorMallName;
    }

    public long getOperatorMallID() {
        return this.operatorMallID;
    }

    public void setOperatorMallID(long operatorMallID) {
        this.operatorMallID = operatorMallID;
    }

    public int getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(int taskStatus) {
        this.taskStatus = taskStatus;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getNextExecTime() {
        return nextExecTime;
    }

    public void setNextExecTime(LocalDateTime nextExecTime) {
        this.nextExecTime = nextExecTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
