package com.jdd.mallcoo.crm.risk.control.client.vo.v3;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
public class ComsumeVO {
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
     * 消费时间
     */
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
