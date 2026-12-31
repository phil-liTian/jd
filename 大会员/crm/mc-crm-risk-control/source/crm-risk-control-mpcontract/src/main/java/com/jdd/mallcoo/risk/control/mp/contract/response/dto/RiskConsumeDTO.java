package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@ApiModel
public class RiskConsumeDTO {
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 商户id
     */
    @ApiModelProperty(value = "商户id", required = true)
    private Long shopId;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称", required = true)
    private String shopName;
    /**
     * 消费时间
     */
    @ApiModelProperty(value = "消费时间", required = true)
    private LocalDateTime tradeTime;
    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额", required = true)
    private BigDecimal amount;
    /**
     * 获得积分
     */
    @ApiModelProperty(value = "获得积分", required = true)
    private BigDecimal bonus;
    /**
     * 类型，1：消费，2：积分
     */
    @ApiModelProperty(value = "类型，1：消费，2：积分", required = true)
    private Integer type;
    /**
     * 外部单号
     */
    @ApiModelProperty(value = "外部单号", required = true)
    private String refId;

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

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
}
