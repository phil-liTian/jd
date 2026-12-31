package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-13
 */
public class GiftExchangeOrderModel {
    /**
     * 礼品名称
     */
    @ApiModelProperty(value = "礼品名称")
    private String giftName;

    /**
     * 兑换时间
     */
    @ApiModelProperty(value = "兑换时间")
    private LocalDateTime exchangeTime;
    /**
     * 实扣积分
     */
    @ApiModelProperty(value = "实扣积分")
    private double deductBonus;

    /** 订单状态
     * -1:关闭
     * 1:兑换成功（积分扣减成功，发券成功）
     * 2：积分扣减失败
     * 3：积分扣减成功，发券失败
     * 4：积分扣减成功，发券失败，积分回滚
     */
    @ApiModelProperty(value = "订单状态")
    private Integer exchangeStatus;

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public double getDeductBonus() {
        return deductBonus;
    }

    public void setDeductBonus(double deductBonus) {
        this.deductBonus = deductBonus;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }
}
