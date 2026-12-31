package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-14
 */
public class MQGradeChangeRequest {
    /**
     * 事件ID
     */
    @JsonProperty("EventID")
    private long eventID;
    /**
     * 触发升级商场ID
     */
    @JsonProperty("TriggerMallID")
    private long triggerMallId;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private long userId;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 升降级类型
     */
    @JsonProperty("GradeType")
    private Integer gradeType;

    /**
     * 会员卡等级名称(调整后)
     */
    @JsonProperty("TitleAfter")
    private String titleAfter;
    /**
     * 会员卡等级ID（调整后）
     */
    @JsonProperty("CardTypeAfterID")
    private long cardTypeAfterID;

    /**
     * 会员卡等级名称（调整前）
     */
    @JsonProperty("TitleBefore")
    private String titleBefore;
    /**
     * 会员卡等级ID（调整前）
     */
    @JsonProperty("CardTypeBeforeID")
    private long cardTypeBeforeID;
    /**
     * 升降级时间
     */
    @JsonProperty("CreateTime")
    private String createTime;

    /**
     * 变动备注
     */
    @JsonProperty("Desc")
    private String desc;
    /**
     * 升降级规则ID
     */
    @JsonProperty("GradeChangeRuleID")
    private Long gradeChangeRuleID;

    /**
     * 升降级变更类型
     */
    @JsonProperty("GradeChangeType")
    private Integer gradeChangeType;
    /**
     * 等级变更记录ID
     */
    @JsonProperty("GradeChangeID")
    private String gradeChangeId;

    public long getEventID() {
        return eventID;
    }

    public void setEventID(long eventID) {
        this.eventID = eventID;
    }

    public long getTriggerMallId() {
        return triggerMallId;
    }

    public void setTriggerMallId(long triggerMallId) {
        this.triggerMallId = triggerMallId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public long getCardTypeAfterID() {
        return cardTypeAfterID;
    }

    public void setCardTypeAfterID(long cardTypeAfterID) {
        this.cardTypeAfterID = cardTypeAfterID;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public long getCardTypeBeforeID() {
        return cardTypeBeforeID;
    }

    public void setCardTypeBeforeID(long cardTypeBeforeID) {
        this.cardTypeBeforeID = cardTypeBeforeID;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getGradeChangeRuleID() {
        return gradeChangeRuleID;
    }

    public void setGradeChangeRuleID(Long gradeChangeRuleID) {
        this.gradeChangeRuleID = gradeChangeRuleID;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
    }

    public String getGradeChangeId() {
        return gradeChangeId;
    }

    public void setGradeChangeId(String gradeChangeId) {
        this.gradeChangeId = gradeChangeId;
    }
}
