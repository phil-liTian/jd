package com.jd.mallcoo.crm.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
public class ConsBonusUpdateByTradeIdParam {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 交易id
     */
    private String tradeId;
    /**
     * 积分
     */
    private BigDecimal bonus;
    /**
     * 更新人id
     */
    private Long updaterId;
    /**
     * 更新人名称
     */
    private String updater;
    /**
     * 更新时间
     */
    private LocalDateTime updateTime;

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    private Integer auditStatus;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
