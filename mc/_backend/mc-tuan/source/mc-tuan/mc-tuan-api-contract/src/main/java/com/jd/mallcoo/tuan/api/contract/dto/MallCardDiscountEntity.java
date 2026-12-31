package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

@Schema(description = "会员卡优惠对象DTO")
public class MallCardDiscountEntity {

    @Schema(description = "会员等级Id")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "会员等级名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "市场价")
    @JsonProperty("Price")
    private BigDecimal price;

    @Schema(description = "需支付积分")
    @JsonProperty("PayScore")
    private long payScore;

    @Schema(description = "需支付金额")
    @JsonProperty("PayAmount")
    private BigDecimal payAmount;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }

    public long getPayScore() {
        return payScore;
    }

    public void setPayScore(long payScore) {
        this.payScore = payScore;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }
}