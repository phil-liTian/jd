package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class GiftListResponse extends BaseDto {

    /**
     * 礼品id
     */
    private Long giftId;
    /**
     * 礼品图片
     */
    private List<String> giftImg;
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
     * 类型名称
     */
    private String typeName;
    private Long orderRank;

    /**
     * 状态
     */
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getOrderRank() {
        return orderRank;
    }

    public void setOrderRank(Long orderRank) {
        this.orderRank = orderRank;
    }

    public Long getGiftId() {
        return giftId;
    }

    public void setGiftId(Long giftId) {
        this.giftId = giftId;
    }

    public List<String> getGiftImg() {
        return giftImg;
    }

    public void setGiftImg(List<String> giftImg) {
        this.giftImg = giftImg;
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

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }
}
