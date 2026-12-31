package com.jdd.mallcoo.crm.risk.control.entity.json;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
public class RiskConsume {
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 商户id
     */
    private Long shopId;
    /**
     * 商户名称
     */
    private String shopName;
    /**
     * 消费时间
     */
    private LocalDateTime tradeTime;
    /**
     * 消费金额
     */
    private BigDecimal amount;
    /**
     * 获得积分
     */
    private BigDecimal bonus;
    /**
     * 类型，1：消费，2：积分
     */
    private Integer type;
    /**
     * 外部单号
     */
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
