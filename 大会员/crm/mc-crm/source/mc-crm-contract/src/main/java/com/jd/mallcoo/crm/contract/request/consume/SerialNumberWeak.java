package com.jd.mallcoo.crm.contract.request.consume;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class SerialNumberWeak {

    private Long projectId;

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

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    /**
     * 商户ID ShopID和ShopCode必须填写一个
     */
    private Long shopId;
    /**
     * 第三方商户编号 ShopID和ShopCode必须填写一个
     */
    private String shopCode;
    /**
     * 消费金额
     */
    private BigDecimal amount;
    /**
     * 交易时间
     */
    private LocalDateTime tradeTime;
    /**
     * 设备ID
     */
    private String deviceId;
    /**
     * 交易流水号
     */
    private String tradeSerialNo;
}
