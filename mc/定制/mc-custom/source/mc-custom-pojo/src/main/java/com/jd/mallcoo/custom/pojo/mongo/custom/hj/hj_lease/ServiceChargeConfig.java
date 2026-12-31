package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import org.springframework.data.mongodb.core.mapping.Field;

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
    @Field(value = "LockerType")
    private Integer lockerType;

    /**
     * 自定义标题
     */
    @Field(value = "CustomTitle")
    private String customTitle;

    /**
     * 时间分钟(单位时间)
     */
    @Field(value = "TimeMinute")
    private Integer timeMinute;

    /**
     * 免费时间分钟(单位时间)
     */
    @Field(value = "FreeTimeMinute")
    private Integer freeTimeMinute;

    /**
     * 最大产生费用金额
     */
    @Field(value = "MaxMoney")
    private BigDecimal maxMoney;

    /**
     * 金额 费用 （按次收费:每次金额； 按时收费：单位时间收费金额）
     */
    @Field(value = "Amount")
    private BigDecimal amount;

    /**
     * 服务费 抵扣配置
     */
    @Field(value = "ServiceAmountConfigs")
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
