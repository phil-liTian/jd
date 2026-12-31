package com.jdd.mallcoo.crm.risk.control.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class Consume2QueryRequest {
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long projectId;
    /**
     * 商户id
     */
    @JsonProperty("ShopID")
    private Long shopId;
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;
    /**
     * 金额
     */
    @JsonProperty("Amount")
    private BigDecimal amount;
    /**
     * 渠道
     */
    @JsonProperty("ConsBonusOrigin")
    private Integer consBonusOrigin;
    /**
     * 起始消费时间
     */
    @JsonProperty("TradeStartTime")
    private LocalDateTime tradeStartTime;
    /**
     * 截止消费时间
     */
    @JsonProperty("TradeEndTime")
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

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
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
