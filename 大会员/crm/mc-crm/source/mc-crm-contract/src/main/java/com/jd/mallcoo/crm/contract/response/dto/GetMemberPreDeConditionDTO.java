package com.jd.mallcoo.crm.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetMemberPreDeConditionDTO {

    /**
     * 用户UID
     */
    @ApiModelProperty(value = "用户UID")
    private Long userId;

    @ApiModelProperty("用户外部编号")
    @JsonProperty("userRefId")
    private String refId;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;


    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;


    /**
     * 计算开始时间
     */
    @ApiModelProperty(value = "计算开始时间")
    private LocalDateTime startTime;


    /**
     * 计算结束时间
     */
    @ApiModelProperty(value = "计算结束时间")
    private LocalDateTime endTime;


    /**
     * 计算执行时间
     */
    @ApiModelProperty(value = "计算执行时间")
    private LocalDateTime runTime;


    /**
     * 调整前等级
     */
    @ApiModelProperty(value = "调整前等级")
    private Long cardTypeBeforeId;


    /**
     * 调整前等级名称
     */
    @ApiModelProperty(value = "调整前等级名称")
    private String titleBefore;


    /**
     * 需要调整的目标等级
     */
    @ApiModelProperty(value = "需要调整的目标等级")
    private Long cardTypeAfterId;


    /**
     * 需要调整的目标等级名称
     */
    @ApiModelProperty(value = "需要调整的目标等级名称")
    private String titleAfter;


    /**
     * 是否降级
     */
    @ApiModelProperty(value = "是否降级")
    private int isDe;


    /**
     * 降级预计算周期详情
     */
    @ApiModelProperty(value = "降级预计算周期详情")
    private List<GetMemberPreDeDetailModelDTO> mallCardPreDeDetailList;


    /**
     * 降级描述（Remark）
     */
    @ApiModelProperty(value = "降级描述")
    private String remark;


    /**
     * 降级规则ID
     */
    @ApiModelProperty(value = "降级规则ID")
    private Long gradeChangeRuleId;


    /**
     * 规则升降级数值
     */
    @ApiModelProperty(value = " 规则升降级数值")
    private BigDecimal conditionValue;


    /**
     * MallCard升降级数值
     */
    @ApiModelProperty(value = "MallCard升降级数值")
    private BigDecimal mallCardConditionValue;


    /**
     * 降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于
     */
    @ApiModelProperty(value = "降级条件:1:积分小于, 2:金额小于, 3:消费次数小于, 4:消费积分小于")
    private int deGradeCondition;


    /**
     * 保级进度
     */
    @ApiModelProperty(value = "保级进度")
    private String gradingPlannedSpeed;


    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getRefId() {
        return this.refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public int getIsDe() {
        return isDe;
    }

    public void setIsDe(int isDe) {
        this.isDe = isDe;
    }

    public List<GetMemberPreDeDetailModelDTO> getMallCardPreDeDetailList() {
        return mallCardPreDeDetailList;
    }

    public void setMallCardPreDeDetailList(List<GetMemberPreDeDetailModelDTO> mallCardPreDeDetailList) {
        this.mallCardPreDeDetailList = mallCardPreDeDetailList;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getGradeChangeRuleId() {
        return gradeChangeRuleId;
    }

    public void setGradeChangeRuleId(Long gradeChangeRuleId) {
        this.gradeChangeRuleId = gradeChangeRuleId;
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

    public int getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(int deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }

    public String getGradingPlannedSpeed() {
        return gradingPlannedSpeed;
    }

    public void setGradingPlannedSpeed(String gradingPlannedSpeed) {
        this.gradingPlannedSpeed = gradingPlannedSpeed;
    }

}
