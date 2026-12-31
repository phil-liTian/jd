package com.jd.mallcoo.custom.mp.contract.response.hjlease;


import java.math.BigDecimal;
import java.util.List;

public class ServiceChargeConfig {
    /**
     * 柜子类型
     * 0: 非柜子(其他物品)
     * 1: 大柜
     * 2: 中柜
     * 3: 小柜
     */
    private Integer lockerType;

    private String customTitle;

    /**
     * 时间分钟
     */
    private Integer timeMinute;

    /**
     * 金额 费用
     */
    private BigDecimal amount;


    /**
     * 免费时间分钟(单位时间)
     */
    private Integer freeTimeMinute;

    /**
     * 最大产生费用金额
     */
    private BigDecimal maxMoney;

    /**
     * 服务费
     */
    private List<CardServiceAmountConfig> serviceAmountConfigs;

    public String getCustomTitle() {
        return customTitle;
    }

    public void setCustomTitle(String customTitle) {
        this.customTitle = customTitle;
    }

    public Integer getLockerType() {
        return lockerType;
    }

    public void setLockerType(Integer lockerType) {
        this.lockerType = lockerType;
    }

    public Integer getTimeMinute() {
        return timeMinute;
    }

    public void setTimeMinute(Integer timeMinute) {
        this.timeMinute = timeMinute;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public List<CardServiceAmountConfig> getServiceAmountConfigs() {
        return serviceAmountConfigs;
    }

    public void setServiceAmountConfigs(List<CardServiceAmountConfig> serviceAmountConfigs) {
        this.serviceAmountConfigs = serviceAmountConfigs;
    }

    public Integer getFreeTimeMinute() {
        return freeTimeMinute;
    }

    public void setFreeTimeMinute(Integer freeTimeMinute) {
        this.freeTimeMinute = freeTimeMinute;
    }

    public BigDecimal getMaxMoney() {
        return maxMoney;
    }

    public void setMaxMoney(BigDecimal maxMoney) {
        this.maxMoney = maxMoney;
    }
}
