package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveGiftRequest extends IdRequest {
    /**
     * 礼品id
     */
    private Long giftId;
    /**
     * 礼品名称
     */
    private String giftName;

    /**
     * 积分
     */
    private Long payBonus;
    /**
     * 市场价
     */
    private Double marketPrice;
    /**
     * 单价
     */
    private Double payMoney;
    /**
     * 支付方式
     */
    private Integer payType;
    /**
     * 礼品类型
     */
    private String typeName;;

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
        this.giftId = giftId;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public Long getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Long payBonus) {
        this.payBonus = payBonus;
    }

    public Double getMarketPrice() {
        return marketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        this.marketPrice = marketPrice;
    }

    public Double getPayMoney() {
        return payMoney;
    }

    public void setPayMoney(Double payMoney) {
        this.payMoney = payMoney;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }
}