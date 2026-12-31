package com.jd.mallcoo.custom.contract.response.hjLease;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class ServiceChargeConfigModel {
    /**
     * 柜子类型
     * 0: 非柜子(其他物品)
     * 1: 小柜
     * 2: 中柜
     * 3: 大柜
     */
    @ApiModelProperty(value = "柜子类型")
    private Integer lockerType;
    @ApiModelProperty(value = "柜子数量")
    private Integer lockerCount;

    /**
     * 自定义标题
     */
    @ApiModelProperty(value = "自定义标题")
    private String customTitle;

    /**
     * 时间分钟
     */
    @ApiModelProperty(value = "时间分钟")
    private Integer timeMinute;

    /**
     * 金额 费用
     */
    @ApiModelProperty(value = "金额 费用")
    private BigDecimal amount;

    /**
     * 服务费 抵扣配置
     */
    @ApiModelProperty(value = "服务费 抵扣配置")
    private List<CardServiceAmountConfigModel> serviceAmountConfigs;

    public Integer getLockerCount() {
        return lockerCount;
    }

    public void setLockerCount(Integer lockerCount) {
        this.lockerCount = lockerCount;
    }

    public Integer getLockerType() {
        return lockerType;
    }

    public void setLockerType(Integer lockerType) {
        this.lockerType = lockerType;
    }

    public String getCustomTitle() {
        return customTitle;
    }

    public void setCustomTitle(String customTitle) {
        this.customTitle = customTitle;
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

    public List<CardServiceAmountConfigModel> getServiceAmountConfigs() {
        return serviceAmountConfigs;
    }

    public void setServiceAmountConfigs(List<CardServiceAmountConfigModel> serviceAmountConfigs) {
        this.serviceAmountConfigs = serviceAmountConfigs;
    }
}
