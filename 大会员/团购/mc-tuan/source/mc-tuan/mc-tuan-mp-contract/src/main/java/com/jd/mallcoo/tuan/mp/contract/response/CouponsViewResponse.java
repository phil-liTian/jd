package com.jd.mallcoo.tuan.mp.contract.response;

import java.math.BigDecimal;
import java.util.List;

public class CouponsViewResponse {
    private boolean isCanReDelivery;
    private List<OrderItemDto> orderItemList;
    private List<OrderGoodsInfoDto> coupons;
    private String currentOrderItemId;
    private BigDecimal orderAmount;
    private boolean refundAble;
    private String refundStatus;
    private String groupCouponTxt;

    public boolean getIsCanReDelivery() {
        return isCanReDelivery;
    }

    public void setIsCanReDelivery(boolean canReDelivery) {
        isCanReDelivery = canReDelivery;
    }

    public List<OrderItemDto> getOrderItemList() {
        return orderItemList;
    }

    public void setOrderItemList(List<OrderItemDto> orderItemList) {
        this.orderItemList = orderItemList;
    }

    public List<OrderGoodsInfoDto> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<OrderGoodsInfoDto> coupons) {
        this.coupons = coupons;
    }

    public String getCurrentOrderItemId() {
        return currentOrderItemId;
    }

    public void setCurrentOrderItemId(String currentOrderItemId) {
        this.currentOrderItemId = currentOrderItemId;
    }

    public BigDecimal getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(BigDecimal orderAmount) {
        this.orderAmount = orderAmount;
    }

    public boolean getRefundAble() {
        return refundAble;
    }

    public void setRefundAble(boolean refundAble) {
        this.refundAble = refundAble;
    }

    public String getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(String refundStatus) {
        this.refundStatus = refundStatus;
    }

    public String getGroupCouponTxt() {
        return groupCouponTxt;
    }

    public void setGroupCouponTxt(String groupCouponTxt) {
        this.groupCouponTxt = groupCouponTxt;
    }
}