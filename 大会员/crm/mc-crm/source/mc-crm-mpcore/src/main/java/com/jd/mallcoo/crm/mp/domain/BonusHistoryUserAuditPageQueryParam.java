package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
public class BonusHistoryUserAuditPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 处理状态
     */
    private Integer auditStatus;
    /**
     * 积分类型
     */
    private Integer bonusAction;
    /**
     * 起始积分时间
     */
    private LocalDateTime bonusTimeStart;
    /**
     * 截止积分时间
     */
    private LocalDateTime bonusTimeEnd;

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

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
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
}
