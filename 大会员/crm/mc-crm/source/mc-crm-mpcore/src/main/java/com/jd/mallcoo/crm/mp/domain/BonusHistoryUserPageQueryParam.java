package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
public class BonusHistoryUserPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 会员id
     */
    private Long memberId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 积分池id
     */
    private Long bonusPoolId;
    /**
     * 积分类型
     */
    private Integer bonusAction;
    /**
     * 起始积分变更时间
     */
    private LocalDateTime bonusTimeStart;
    /**
     * 截止积分变更时间
     */
    private LocalDateTime bonusTimeEnd;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 作废状态 0:未设置，1：正常，2：废弃
     */
    private Integer discardStatus;

    /**
     * 审核状态
     */
    private Integer auditStatus;

    /**
     * 起始创建时间
     */
    private LocalDateTime createTimeStart;

    /**
     * 截止创建时间
     */
    private LocalDateTime createTimeEnd;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public LocalDateTime getBonusTimeStart() {
        return bonusTimeStart;
    }

    public void setBonusTimeStart(LocalDateTime bonusTimeStart) {
        this.bonusTimeStart = bonusTimeStart;
    }

    public LocalDateTime getBonusTimeEnd() {
        return bonusTimeEnd;
    }

    public void setBonusTimeEnd(LocalDateTime bonusTimeEnd) {
        this.bonusTimeEnd = bonusTimeEnd;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
