package com.jdd.mallcoo.crm.risk.control.client.vo.v3;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
public class ComsumeQueryRequest {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 商户id
     */
    private Long shopId;
    /**
     * 金额
     */
    private BigDecimal amount;
    /**
     * 渠道
     */
    private Integer consBonusOrigin;
    /**
     * 起始消费时间
     */
    private LocalDateTime tradeStartTime;
    /**
     * 截止消费时间
     */
    private LocalDateTime tradeEndTime;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public LocalDateTime getTradeStartTime() {
        return tradeStartTime;
    }

    public void setTradeStartTime(LocalDateTime tradeStartTime) {
        this.tradeStartTime = tradeStartTime;
    }

    public LocalDateTime getTradeEndTime() {
        return tradeEndTime;
    }

    public void setTradeEndTime(LocalDateTime tradeEndTime) {
        this.tradeEndTime = tradeEndTime;
    }
}
