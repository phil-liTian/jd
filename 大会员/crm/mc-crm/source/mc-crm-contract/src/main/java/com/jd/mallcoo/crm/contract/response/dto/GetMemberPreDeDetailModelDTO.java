package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class GetMemberPreDeDetailModelDTO {
    /**
     * 降级规则ID
     */
    @ApiModelProperty(value = "降级规则ID")
    private Long gradeChangeRuleID ;

    /**
     * 升降级数值
     */
    @ApiModelProperty(value = "升降级数值")
    private BigDecimal conditionValue ;

    /**
     * member升降级数值
     */
    @ApiModelProperty(value = "member升降级数值")
    private BigDecimal mallCardConditionValue;

    /**
     * 降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内
     */
    @ApiModelProperty(value = "降级时间条件：1:最近一年, 2:本财年, 3:变为当前等级之日起n年内或者n月内")
    private int deGradeTimeCondition ;

    /**
     * 降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于,
     */
    @ApiModelProperty(value = "降级条件：1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于, ")
    private int deGradeCondition ;

    /**
     * 升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内, 69代表9个月内,
     */
    @ApiModelProperty(value = "升降级时间年条件（变为当前等级之日起n年内）:1代表一年, 2代表二年, 3代表三年, 4代表四年, 5代表五年, 63代表3个月内, 66代表6个月内, 69代表9个月内, ")
    private int gradeTimeYearCondition ;

    /**
     * 计算开始时间（StartTime）
     */
    @ApiModelProperty(value = "计算开始时间")
    private LocalDateTime startTime ;

    /**
     * 计算结束时间（EndTime）
     */
    @ApiModelProperty(value = "计算结束时间")
    private LocalDateTime endTime ;

    /**
     * 计算执行时间（RunTime）
     */
    @ApiModelProperty(value = "计算执行时间")
    private LocalDateTime runTime ;

    /**
     * 是否降级（IsDe）：1代表是，0代表否
     */
    @ApiModelProperty(value = "是否降级")
    private int isDe ;

    /**
     * 调整前等级（CardTypeBeforeID）
     */
    @ApiModelProperty(value = "调整前等级")
    private Long cardTypeBeforeID ;


    /**
     * 调整前等级名称（TitleBefore）
     */
    @ApiModelProperty(value = "调整前等级名称")
    private String titleBefore ;

    /**
     * 需要调整的目标等级（CardTypeAfterID）
     */
    @ApiModelProperty(value = "需要调整的目标等级")
    private Long cardTypeAfterID ;

    /**
     * 需要调整的目标等级名称（TitleAfter）
     */
    @ApiModelProperty(value = "需要调整的目标等级名称")
    private String titleAfter ;

    /**
     * 降级描述（Remark）
     */
    @ApiModelProperty(value = "降级描述")
    private String remark ;


    /**
     * 保级进度
     */
    @ApiModelProperty(value = "保级进度")
    private String gradingPlannedSpeed ;

    /**
     * 条件类型，1代表“或”，2代表“且”
     */
    @ApiModelProperty(value = "条件类型，1代表“或”，2代表“且”")
    private Integer conditionType;

    public Integer getConditionType() {
        return conditionType;
    }

    public void setConditionType(Integer conditionType) {
        this.conditionType = conditionType;
    }

    public Integer getCustomNumber() {
        return customNumber;
    }

    public void setCustomNumber(Integer customNumber) {
        this.customNumber = customNumber;
    }

    /**
     * 自定义-年月日，数值
     */
    private Integer customNumber;


    public Long getGradeChangeRuleID() {
        return gradeChangeRuleID;
    }

    public void setGradeChangeRuleID(Long gradeChangeRuleID) {
        this.gradeChangeRuleID = gradeChangeRuleID;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public BigDecimal getMallCardConditionValue() {
        return mallCardConditionValue;
    }

    public void setMallCardConditionValue(BigDecimal mallCardConditionValue) {
        this.mallCardConditionValue = mallCardConditionValue;
    }

    public int getDeGradeTimeCondition() {
        return deGradeTimeCondition;
    }

    public void setDeGradeTimeCondition(int deGradeTimeCondition) {
        this.deGradeTimeCondition = deGradeTimeCondition;
    }

    public int getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(int deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }

    public int getGradeTimeYearCondition() {
        return gradeTimeYearCondition;
    }

    public void setGradeTimeYearCondition(int gradeTimeYearCondition) {
        this.gradeTimeYearCondition = gradeTimeYearCondition;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
    }

    public int getIsDe() {
        return isDe;
    }

    public void setIsDe(int isDe) {
        this.isDe = isDe;
    }

    public Long getCardTypeBeforeID() {
        return cardTypeBeforeID;
    }

    public void setCardTypeBeforeID(Long cardTypeBeforeID) {
        this.cardTypeBeforeID = cardTypeBeforeID;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public Long getCardTypeAfterID() {
        return cardTypeAfterID;
    }

    public void setCardTypeAfterID(Long cardTypeAfterID) {
        this.cardTypeAfterID = cardTypeAfterID;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getGradingPlannedSpeed() {
        return gradingPlannedSpeed;
    }

    public void setGradingPlannedSpeed(String gradingPlannedSpeed) {
        this.gradingPlannedSpeed = gradingPlannedSpeed;
    }

}
