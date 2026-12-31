package com.jd.mallcoo.custom.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class GetOrderInfoResponse {
    private String parkName;
    private Integer parkID;
    /**
     * 车场编号
     */
    private String parkCode;
    /**
     * 猫酷订单编号
     */
    private String orderTradeNo;
    private String paymentPlatformTradeNo;
    /**
     * 线下车场订单号
     */
    private String feeID;
    private String plateNo;
    private String barcode;
    private Long parkingMinutes;
    private String cardNo;
    private String mobile;
    /**
     * 应收费用(单位分)
     */
    private Integer parkingFee;
    /**
     * 实际支付费用(单位分)
     */
    private Integer orderPrice;
    private String payChannel;
    private String payType;
    private String orderPayStatus;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime payTime;
    private String parkDiscountStatus;
    private String parkRefundStatus;
    private String parkOrderStatus;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime entryTime;
    private String outTime;
    private Long paidAmount;
    private String openID;
    private List<Discount> discountList;

    public String getParkCode() {
        return parkCode;
    }

    public void setParkCode(String parkCode) {
        this.parkCode = parkCode;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public Integer getParkID() {
        return parkID;
    }

    public void setParkID(Integer parkID) {
        this.parkID = parkID;
    }

    public String getOrderTradeNo() {
        return orderTradeNo;
    }

    public void setOrderTradeNo(String orderTradeNo) {
        this.orderTradeNo = orderTradeNo;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public String getFeeID() {
        return feeID;
    }

    public void setFeeID(String feeID) {
        this.feeID = feeID;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getBarcode() {
        return barcode;
    }

    public void setBarcode(String barcode) {
        this.barcode = barcode;
    }

    public Long getParkingMinutes() {
        return parkingMinutes;
    }

    public void setParkingMinutes(Long parkingMinutes) {
        this.parkingMinutes = parkingMinutes;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getParkingFee() {
        return parkingFee;
    }

    public void setParkingFee(Integer parkingFee) {
        this.parkingFee = parkingFee;
    }

    public Integer getOrderPrice() {
        return orderPrice;
    }

    public void setOrderPrice(Integer orderPrice) {
        this.orderPrice = orderPrice;
    }

    public String getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(String payChannel) {
        this.payChannel = payChannel;
    }

    public String getPayType() {
        return payType;
    }

    public void setPayType(String payType) {
        this.payType = payType;
    }

    public String getOrderPayStatus() {
        return orderPayStatus;
    }

    public void setOrderPayStatus(String orderPayStatus) {
        this.orderPayStatus = orderPayStatus;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public String getParkDiscountStatus() {
        return parkDiscountStatus;
    }

    public void setParkDiscountStatus(String parkDiscountStatus) {
        this.parkDiscountStatus = parkDiscountStatus;
    }

    public String getParkRefundStatus() {
        return parkRefundStatus;
    }

    public void setParkRefundStatus(String parkRefundStatus) {
        this.parkRefundStatus = parkRefundStatus;
    }

    public String getParkOrderStatus() {
        return parkOrderStatus;
    }

    public void setParkOrderStatus(String parkOrderStatus) {
        this.parkOrderStatus = parkOrderStatus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    public String getOutTime() {
        return outTime;
    }

    public void setOutTime(String outTime) {
        this.outTime = outTime;
    }

    public Long getPaidAmount() {
        return paidAmount;
    }

    public void setPaidAmount(Long paidAmount) {
        this.paidAmount = paidAmount;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public List<Discount> getDiscountList() {
        return discountList;
    }

    public void setDiscountList(List<Discount> discountList) {
        this.discountList = discountList;
    }

    public static class Discount {

        private String name;
        private Long amount;
        private Long munite;
        private Long remark;

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public Long getAmount() {
            return amount;
        }

        public void setAmount(Long amount) {
            this.amount = amount;
        }

        public Long getMunite() {
            return munite;
        }

        public void setMunite(Long munite) {
            this.munite = munite;
        }

        public Long getRemark() {
            return remark;
        }

        public void setRemark(Long remark) {
            this.remark = remark;
        }
    }
}
