package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
public class MemberPreDeWrapperDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 会员池ID
     */
    @ApiModelProperty(value = "会员池ID")
    private Long memberPoolId;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     * 会员卡ID
     */
    @ApiModelProperty(value = "会员卡ID")
    private Long memberId;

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
     * 目标等级
     */
    @ApiModelProperty(value = "目标等级")
    private Long cardTypeAfterId;

    /**
     * 目标等级名称
     */
    @ApiModelProperty(value = "目标等级名称")
    private String titleAfter;

    /**
     * 是否降级 0:否|1:是
     */
    @ApiModelProperty(value = "是否降级 0:否|1:是")
    private Integer isDe;

    /**
     * 降级描述
     */
    private String bizRemark;

    /**
     * 升降级数值
     */
    @ApiModelProperty(value = "升降级数值")
    private BigDecimal conditionValue;

    /**
     * 当前会员升降级数值
     */
    @ApiModelProperty(value = "当前会员升降级数值")
    private BigDecimal currentConditionValue;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    private LocalDateTime updateTime;

    /**
     * 降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于|
     */
    @ApiModelProperty(value = "降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于")
    private Integer deGradeCondition;

    /**
     * 会员池名称
     */
    private String memberPoolName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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

    public String getBizRemark() {
        return bizRemark;
    }

    public void setBizRemark(String bizRemark) {
        this.bizRemark = bizRemark;
    }

    public Integer getIsDe() {
        return isDe;
    }

    public void setIsDe(Integer isDe) {
        this.isDe = isDe;
    }

    public BigDecimal getConditionValue() {
        return conditionValue;
    }

    public void setConditionValue(BigDecimal conditionValue) {
        this.conditionValue = conditionValue;
    }

    public BigDecimal getCurrentConditionValue() {
        return currentConditionValue;
    }

    public void setCurrentConditionValue(BigDecimal currentConditionValue) {
        this.currentConditionValue = currentConditionValue;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getDeGradeCondition() {
        return deGradeCondition;
    }

    public void setDeGradeCondition(Integer deGradeCondition) {
        this.deGradeCondition = deGradeCondition;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }
}
