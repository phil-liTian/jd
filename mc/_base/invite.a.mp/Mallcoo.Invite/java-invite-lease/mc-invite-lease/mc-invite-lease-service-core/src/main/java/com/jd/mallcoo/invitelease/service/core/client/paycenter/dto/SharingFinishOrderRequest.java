package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class SharingFinishOrderRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 店铺ID
     */
    private Long shopId;

    /**
     * 平台子商户ID，和店铺ID二选一，优先使用ShopId
     */
    private Long mchId;

    /**
     * 完结分账单号，业务完结分账单号，注意唯一
     */
    private String sharingOrderNo;

    /**
     * 业务订单号
     */
    private String orderNo;

    /**
     * 完结描述
     */
    private String description;

    /**
     * 应用类型（交易中心）
     */
    private Integer payTarget;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Long getMchId() {
        return mchId;
    }

    public void setMchId(Long mchId) {
        this.mchId = mchId;
    }

    public String getSharingOrderNo() {
        return sharingOrderNo;
    }

    public void setSharingOrderNo(String sharingOrderNo) {
        this.sharingOrderNo = sharingOrderNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getPayTarget() {
        return payTarget;
    }

    public void setPayTarget(Integer payTarget) {
        this.payTarget = payTarget;
    }
}
