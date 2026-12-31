package com.jdd.mallcoo.crm.risk.control.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class Comsume2VO {
    /**
     * 商户id
     */
    @JsonProperty("ShopID")
    private Long shopId;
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
     * 消费时间
     */
    @JsonProperty("TradeTime")
    private LocalDateTime tradeTime;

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

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }
}
