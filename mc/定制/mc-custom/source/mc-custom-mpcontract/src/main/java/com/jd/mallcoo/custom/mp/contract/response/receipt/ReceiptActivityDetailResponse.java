package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionOperatorDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 小票活动详情响应
 */
@ApiModel(value = "小票活动详情响应")
public class ReceiptActivityDetailResponse extends ReceiptActivityResponse {


    /**
     * 最大营销金额
     * 营销金额上限
     */
    @ApiModelProperty(value = "最大营销金额")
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
    @ApiModelProperty(value = "限制类型: 1：每日 2：每周 3：每月 4：每季度 5：每年 ")
    private Integer limitType;

    /**
     * 单店铺【类型】限制次数
     */
    @ApiModelProperty(value = "单店铺【类型】限制次数")
    private Integer limitPerStore;

    /**
     * 单店铺活动期间限制次数
     */
    @ApiModelProperty(value = "单店铺活动期间限制次数")
    private Integer activityPeriodLimitPerStore;

    /**
     * 实时触发事件筛选条件组
     */
    @ApiModelProperty(value = "实时触发事件筛选条件组")
    private ConditionOperatorDto sendEventConditionGroup;

    /**
     * 消费时间限制
     * 1：均需要在活动有效期内
     * 2：均需要在活动有效期内，且必须在同一天
     * 3：均需要在活动有效期内，且必须在同一个自然周内
     * 4：均需要在活动有效期内，且必须在同一个自然月内
     */
    @ApiModelProperty(value = "消费时间限制")
    private Integer consumptionTimeLimit;

    /**
     * 活动互斥字段 - 包含其他活动ID列表
     */
    @ApiModelProperty(value = "活动互斥字段")
    private List<Long> mutuallyExclusiveActivityIds;
    private List<String> mutuallyExclusiveActivityIdsStr;

    public List<String> getMutuallyExclusiveActivityIdsStr() {
        return mutuallyExclusiveActivityIdsStr;
    }

    public void setMutuallyExclusiveActivityIdsStr(List<String> mutuallyExclusiveActivityIdsStr) {
        this.mutuallyExclusiveActivityIdsStr = mutuallyExclusiveActivityIdsStr;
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

    public Integer getMarketingAmount() {
        return marketingAmount;
    }

    public void setMarketingAmount(Integer marketingAmount) {
        this.marketingAmount = marketingAmount;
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

    public Integer getActivityPeriodLimitPerStore() {
        return activityPeriodLimitPerStore;
    }

    public void setActivityPeriodLimitPerStore(Integer activityPeriodLimitPerStore) {
        this.activityPeriodLimitPerStore = activityPeriodLimitPerStore;
    }

    public ConditionOperatorDto getSendEventConditionGroup() {
        return sendEventConditionGroup;
    }

    public void setSendEventConditionGroup(ConditionOperatorDto sendEventConditionGroup) {
        this.sendEventConditionGroup = sendEventConditionGroup;
    }
}