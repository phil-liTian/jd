package com.jd.mallcoo.crm.mp.contract.response.dto;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2022-05-07
 */
public class BonusClearDetailsSimpleDTO {
    /**
     * 主键
     */
    private Long id;

    /**
     * 积分变更记录Id
     */
    private Long bonusHistoryUserId;

    /**
     * 项目Id
     */
    private Long projectId;

    /**
     * 项目名称
     */
    private String projectName;

    /**
     * 清零积分
     */
    private BigDecimal clearBonus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getBonusHistoryUserId() {
        return bonusHistoryUserId;
    }

    public void setBonusHistoryUserId(Long bonusHistoryUserId) {
        this.bonusHistoryUserId = bonusHistoryUserId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public BigDecimal getClearBonus() {
        return clearBonus;
    }

    public void setClearBonus(BigDecimal clearBonus) {
        this.clearBonus = clearBonus;
    }
}
