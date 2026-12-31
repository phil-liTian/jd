package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.model.ConditionOperator;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 小票活动
 */
@Document(collection = "ReceiptActivity")
public class ReceiptActivity extends BaseMallIdEntity {


    /**
     * 活动名称
     */
    private String activityName;


    /**
     * 有效开始时间
     */
    private LocalDateTime effectiveStartTime;

    /**
     * 有效结束时间
     */
    private LocalDateTime effectiveEndTime;

    /**
     * 小票数量限制
     */
    private Integer receiptCountLimit;

    /**
     * 投放量
     */
    private Integer deliveryCount;

    /**
     * 剩余量
     */
    private Integer remainCount;

    /**
     * 启用状态
     * 1：启用
     * 0：禁用
     */
    private Integer status;

    /**
     * 从未启用标识
     * true：从未启用过
     * false：已经启用过
     */
    private Boolean neverEnabled;

    /**
     * 活动描述
     */
    private String desc;

    //region 新增字段

    /**
     * 申请编号
     */
    private String applicationNumber;

    /**
     * 使用范围（枚举： 全部礼宾台/指定礼宾台）
     */
    private Integer usageScope;

    /**
     * 具体礼宾台（包含礼宾台ID）
     */
    private List<Long> conciergeIds;

    /**
     * 营销金额
     * 营销金额上限
     */
    private Integer marketingAmount;

    /**
     * 限制类型
     * 1：每日
     * 2：每周
     * 3：每月
     * 4：每季度
     * 5：每年
     * 6：活动期间
     */
    private Integer limitType;

    /**
     * 单店铺【类型】限制次数
     */
    private Integer limitPerStore;

    /**
     * 单店铺活动期间限制次数
     */
    private Integer activityPeriodLimitPerStore;

    /**
     * 实时触发事件筛选条件组
     */
    private ConditionOperator sendEventConditionGroup;

    /**
     * 消费时间限制
     * 1：均需要在活动有效期内
     * 2：均需要在活动有效期内，且必须在同一天
     * 3：均需要在活动有效期内，且必须在同一个自然周内
     * 4：均需要在活动有效期内，且必须在同一个自然月内
     */
    private Integer consumptionTimeLimit;

    /**
     * 活动互斥字段 - 包含其他活动ID列表
     */
    private List<Long> mutuallyExclusiveActivityIds;

    //endregion

    //region 活动分类
    /**
     * 活动分类ID
     */
    private Long classifyId;
    //endregion


    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDateTime getEffectiveStartTime() {
        return effectiveStartTime;
    }

    public void setEffectiveStartTime(LocalDateTime effectiveStartTime) {
        this.effectiveStartTime = effectiveStartTime;
    }

    public LocalDateTime getEffectiveEndTime() {
        return effectiveEndTime;
    }

    public void setEffectiveEndTime(LocalDateTime effectiveEndTime) {
        this.effectiveEndTime = effectiveEndTime;
    }

    public Integer getReceiptCountLimit() {
        return receiptCountLimit;
    }

    public void setReceiptCountLimit(Integer receiptCountLimit) {
        this.receiptCountLimit = receiptCountLimit;
    }

    public Integer getDeliveryCount() {
        return deliveryCount;
    }

    public void setDeliveryCount(Integer deliveryCount) {
        this.deliveryCount = deliveryCount;
    }

    public Integer getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Boolean getNeverEnabled() {
        return neverEnabled;
    }

    public void setNeverEnabled(Boolean neverEnabled) {
        this.neverEnabled = neverEnabled;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getApplicationNumber() {
        return applicationNumber;
    }

    public void setApplicationNumber(String applicationNumber) {
        this.applicationNumber = applicationNumber;
    }

    public List<Long> getConciergeIds() {
        return conciergeIds;
    }

    public void setConciergeIds(List<Long> conciergeIds) {
        this.conciergeIds = conciergeIds;
    }

    public Integer getMarketingAmount() {
        return marketingAmount;
    }

    public void setMarketingAmount(Integer marketingAmount) {
        this.marketingAmount = marketingAmount;
    }

    public Integer getActivityPeriodLimitPerStore() {
        return activityPeriodLimitPerStore;
    }

    public void setActivityPeriodLimitPerStore(Integer activityPeriodLimitPerStore) {
        this.activityPeriodLimitPerStore = activityPeriodLimitPerStore;
    }

    public Integer getUsageScope() {
        return usageScope;
    }

    public void setUsageScope(Integer usageScope) {
        this.usageScope = usageScope;
    }

    public Integer getLimitType() {
        return limitType;
    }

    public void setLimitType(Integer limitType) {
        this.limitType = limitType;
    }

    public Integer getLimitPerStore() {
        return limitPerStore;
    }

    public void setLimitPerStore(Integer limitPerStore) {
        this.limitPerStore = limitPerStore;
    }

    public ConditionOperator getSendEventConditionGroup() {
        return sendEventConditionGroup;
    }

    public void setSendEventConditionGroup(ConditionOperator sendEventConditionGroup) {
        this.sendEventConditionGroup = sendEventConditionGroup;
    }

    public Integer getConsumptionTimeLimit() {
        return consumptionTimeLimit;
    }

    public void setConsumptionTimeLimit(Integer consumptionTimeLimit) {
        this.consumptionTimeLimit = consumptionTimeLimit;
    }

    public List<Long> getMutuallyExclusiveActivityIds() {
        return mutuallyExclusiveActivityIds;
    }

    public void setMutuallyExclusiveActivityIds(List<Long> mutuallyExclusiveActivityIds) {
        this.mutuallyExclusiveActivityIds = mutuallyExclusiveActivityIds;
    }
}

