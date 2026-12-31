package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.math.BigDecimal;
import java.time.LocalDate;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class SaveGlobalConfigRequest {
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 会员池ID
     */
    private Long bonusPoolId;
    /**
     * 项目ID
     */
    private Long projectId;
    /**
     * 主键id
     */
    private Long id;
    /**
     * 积分价值,一积分价值多少元，不支持输入负数，小数位支持到5位
     */
    private BigDecimal bonusValue;
    /**
     * CRM类型 2|crm2.0 3|crm3.0
     */
    private Long crmType;
    /**
     * 初期积分结算截止日, 仅第一次保存全局配置时生效
     */
    private LocalDate firstIssueEndTime;
    /**
     * 账单结算日,正整数
     */
    private Integer statementDate;
    /**
     * 修改人ID
     */
    private Long updateId;
    /**
     * 修改人
     */
    private String updater;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public BigDecimal getBonusValue() {
        return bonusValue;
    }

    public void setBonusValue(BigDecimal bonusValue) {
        this.bonusValue = bonusValue;
    }

    public Long getCrmType() {
        return crmType;
    }

    public void setCrmType(Long crmType) {
        this.crmType = crmType;
    }

    public LocalDate getFirstIssueEndTime() {
        return firstIssueEndTime;
    }

    public void setFirstIssueEndTime(LocalDate firstIssueEndTime) {
        this.firstIssueEndTime = firstIssueEndTime;
    }

    public Integer getStatementDate() {
        return statementDate;
    }

    public void setStatementDate(Integer statementDate) {
        this.statementDate = statementDate;
    }

    public Long getUpdateId() {
        return updateId;
    }

    public void setUpdateId(Long updateId) {
        this.updateId = updateId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
}
