package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.model.ConditionOperatorDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 保存小票活动请求
 */
@ApiModel(value = "保存小票活动请求")
public class SaveReceiptActivityRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动ID，新增时为空，编辑时必填")
    private Long id;

    @ApiModelProperty(value = "活动名称", required = true)
    @NotBlank(message = "活动名称不能为空")
    private String activityName;

    @ApiModelProperty(value = "有效开始时间", required = true)
    @NotNull(message = "有效开始时间不能为空")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveStartTime;

    @ApiModelProperty(value = "有效结束时间", required = true)
    @NotNull(message = "有效结束时间不能为空")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveEndTime;

    @ApiModelProperty(value = "小票数量限制", required = true)
    @NotNull(message = "小票数量限制不能为空")
    private Integer receiptCountLimit;

    @ApiModelProperty(value = "剩余量变更数量，正数表示增加，负数表示减少，如：10表示增加10，-10表示减少10")
    private Integer remainCountChange;

    @ApiModelProperty(value = "活动描述")
    private String desc;

    //region

    /**
     * 申请编号
     */
    @ApiModelProperty(value = "申请编号")
    private String applicationNumber;

    /**
     * 使用范围（枚举： 全部礼宾台/指定礼宾台）
     */
    @ApiModelProperty(value = "使用范围（枚举： 1：全部礼宾台/ 2：指定礼宾台）")
    private Integer usageScope;

    /**
     * 具体礼宾台（包含礼宾台ID）
     */
    @ApiModelProperty(value = "具体礼宾台（包含礼宾台ID）")
    private List<Long> conciergeIds;

    /**
     * 营销金额
     */
    @ApiModelProperty(value = "营销金额")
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
     * 活动分类ID
     */
    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;
    //endregion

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

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Integer getRemainCountChange() {
        return remainCountChange;
    }

    public void setRemainCountChange(Integer remainCountChange) {
        this.remainCountChange = remainCountChange;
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

    public Integer getUsageScope() {
        return usageScope;
    }

    public void setUsageScope(Integer usageScope) {
        this.usageScope = usageScope;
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