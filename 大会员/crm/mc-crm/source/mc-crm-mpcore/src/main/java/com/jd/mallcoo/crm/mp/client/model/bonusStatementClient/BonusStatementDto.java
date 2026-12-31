package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.time.LocalDateTime;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class BonusStatementDto {
    /**
     * 主键id
     */
    private Long id;
    /**
     * 积分池ID
     */
    private Long bonusPoolId;
    /**
     * 期数
     */
    private Integer issue;
    /**
     * 往期数据将锁定
     */
    private Boolean hasLocked;
    /**
     * 积分结算截至时间
     */
    private LocalDateTime statementEndTime;
    /**
     * 积分结算开始时间
     */
    private LocalDateTime statementStartTime;
    /**
     * 积分结算状态
     */
    private Integer statementStatus;
    /**
     * 错误原因
     */
    private String errMessage;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getIssue() {
        return issue;
    }

    public void setIssue(Integer issue) {
        this.issue = issue;
    }

    public Boolean getHasLocked() {
        return hasLocked;
    }

    public void setHasLocked(Boolean hasLocked) {
        this.hasLocked = hasLocked;
    }

    public LocalDateTime getStatementEndTime() {
        return statementEndTime;
    }

    public void setStatementEndTime(LocalDateTime statementEndTime) {
        this.statementEndTime = statementEndTime;
    }

    public LocalDateTime getStatementStartTime() {
        return statementStartTime;
    }

    public void setStatementStartTime(LocalDateTime statementStartTime) {
        this.statementStartTime = statementStartTime;
    }

    public Integer getStatementStatus() {
        return statementStatus;
    }

    public void setStatementStatus(Integer statementStatus) {
        this.statementStatus = statementStatus;
    }

    public String getErrMessage() {
        return errMessage;
    }

    public void setErrMessage(String errMessage) {
        this.errMessage = errMessage;
    }
}
