package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@ApiModel
public class ConsumeQueryRequest {
    /**
     * 商户id
     */
    @NotNull
    @ApiModelProperty(value = "商户id", required = true)
    private Long shopId;
    /**
     * 金额
     */
    @NotNull
    @ApiModelProperty(value = "金额", required = true)
    private BigDecimal amount;
    /**
     * 渠道
     */
    @NotNull
    @ApiModelProperty(value = "渠道", required = true)
    private Integer consBonusOrigin;
    /**
     * 起始消费时间
     */
    @NotNull
    @ApiModelProperty(value = "起始消费时间", required = true)
    private LocalDateTime tradeStartTime;
    /**
     * 截止消费时间
     */
    @NotNull
    @ApiModelProperty(value = "截止消费时间", required = true)
    private LocalDateTime tradeEndTime;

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
