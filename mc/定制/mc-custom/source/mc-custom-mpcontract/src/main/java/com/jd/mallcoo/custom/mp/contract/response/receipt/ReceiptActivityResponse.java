package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 小票活动响应
 */
@ApiModel(value = "小票活动响应")
public class ReceiptActivityResponse {

    @ApiModelProperty(value = "活动ID")
    private String id;

    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private Long mallid;

    @ApiModelProperty(value = "活动名称")
    private String activityName;

    @ApiModelProperty(value = "活动开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveStartTime;

    @ApiModelProperty(value = "活动结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveEndTime;

    @ApiModelProperty(value = "小票数量限制")
    private Integer receiptCountLimit;

    @ApiModelProperty(value = "投放量")
    private Integer deliveryCount;

    @ApiModelProperty(value = "剩余量")
    private Integer remainCount;

    @ApiModelProperty(value = "状态：1-启用，0-禁用")
    private Integer status;

    @ApiModelProperty(value = "从未启用标识：true-从未启用过，false-已经启用过")
    private Boolean neverEnabled;

    @ApiModelProperty(value = "活动描述")
    private String desc;

    @ApiModelProperty(value = "更新用户名")
    private String updator;

    @ApiModelProperty(value = "更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    //region
    @ApiModelProperty(value = "申请编号")
    private String applicationNumber;

    @ApiModelProperty(value = " 使用范围（枚举： 全部礼宾台/指定礼宾台）")
    private Integer usageScope;

    @ApiModelProperty(value = "具体礼宾台（包含礼宾台ID）")
    private List<Long> conciergeIds;

    /**
     * 活动分类ID
     */
    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;

    /**
     * 活动分类名
     */
    @ApiModelProperty(value = "活动分类名")
    private String classifyName;
    //endregion


    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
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

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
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
}