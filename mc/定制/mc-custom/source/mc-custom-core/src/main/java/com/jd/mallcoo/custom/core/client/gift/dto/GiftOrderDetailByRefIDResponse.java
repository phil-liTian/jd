package com.jd.mallcoo.custom.core.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class GiftOrderDetailByRefIDResponse {
    private Long iD;
    private String orderNo;
    private Long realCount;
    private Double realFee;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;
    private Long giftID;
    private String giftName;
    private String giftNo;
    private Integer currencyType;
    private Integer status;
    private Integer reduceFeeStatus;
    private Integer payStatus;
    private Integer giftPayType;
    private Double payMoney;
    private String payOrderId;
    private Integer sendCouponStatus;
    private Double countdownSeconds;
    private String photo;
    private String thumbnail;
    private String couponType;
    private Boolean isShowTakePlace;
    private String takePlace;
    private List<Coupon> couponList;
    private Integer expressType;
    private Integer shipStatus;
    private String trackingNumber;
    private String shippingName;
    private String shippingMobile;
    private String provincialAreas;
    private String shippingAddress;
    private String expressCompany;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime serviceTime;
    private Boolean isVipCard;
    private DiscountRule discount;
    private List<GiftCoupon> giftCoupons;
    private Long refundCount;
    private Double refundAmount;
    private Double refundBonus;
    private String giftRemark;

    public Long getiD() {
        return iD;
    }

    public void setiD(Long iD) {
        this.iD = iD;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getRealCount() {
        return realCount;
    }

    public void setRealCount(Long realCount) {
        this.realCount = realCount;
    }

    public Double getRealFee() {
        return realFee;
    }

    public void setRealFee(Double realFee) {
        this.realFee = realFee;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getGiftID() {
        return giftID;
    }

    public void setGiftID(Long giftID) {
        this.giftID = giftID;
    }

    public String getGiftName() {
        return giftName;
    }

    public void setGiftName(String giftName) {
        this.giftName = giftName;
    }

    public String getGiftNo() {
        return giftNo;
    }

    public void setGiftNo(String giftNo) {
        this.giftNo = giftNo;
    }

    public Integer getCurrencyType() {
        return currencyType;
    }

    public void setCurrencyType(Integer currencyType) {
        this.currencyType = currencyType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getReduceFeeStatus() {
        return reduceFeeStatus;
    }

    public void setReduceFeeStatus(Integer reduceFeeStatus) {
        this.reduceFeeStatus = reduceFeeStatus;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public Integer getGiftPayType() {
        return giftPayType;
    }

    public void setGiftPayType(Integer giftPayType) {
        this.giftPayType = giftPayType;
    }

    public Double getPayMoney() {
        return payMoney;
    }

    public void setPayMoney(Double payMoney) {
        this.payMoney = payMoney;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public Integer getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(Integer sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public Double getCountdownSeconds() {
        return countdownSeconds;
    }

    public void setCountdownSeconds(Double countdownSeconds) {
        this.countdownSeconds = countdownSeconds;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public String getCouponType() {
        return couponType;
    }

    public void setCouponType(String couponType) {
        this.couponType = couponType;
    }

    public Boolean getIsShowTakePlace() {
        return isShowTakePlace;
    }

    public void setIsShowTakePlace(Boolean showTakePlace) {
        isShowTakePlace = showTakePlace;
    }

    public String getTakePlace() {
        return takePlace;
    }

    public void setTakePlace(String takePlace) {
        this.takePlace = takePlace;
    }

    public List<Coupon> getCouponList() {
        return couponList;
    }

    public void setCouponList(List<Coupon> couponList) {
        this.couponList = couponList;
    }

    public Integer getExpressType() {
        return expressType;
    }

    public void setExpressType(Integer expressType) {
        this.expressType = expressType;
    }

    public Integer getShipStatus() {
        return shipStatus;
    }

    public void setShipStatus(Integer shipStatus) {
        this.shipStatus = shipStatus;
    }

    public String getTrackingNumber() {
        return trackingNumber;
    }

    public void setTrackingNumber(String trackingNumber) {
        this.trackingNumber = trackingNumber;
    }

    public String getShippingName() {
        return shippingName;
    }

    public void setShippingName(String shippingName) {
        this.shippingName = shippingName;
    }

    public String getShippingMobile() {
        return shippingMobile;
    }

    public void setShippingMobile(String shippingMobile) {
        this.shippingMobile = shippingMobile;
    }

    public String getProvincialAreas() {
        return provincialAreas;
    }

    public void setProvincialAreas(String provincialAreas) {
        this.provincialAreas = provincialAreas;
    }

    public String getShippingAddress() {
        return shippingAddress;
    }

    public void setShippingAddress(String shippingAddress) {
        this.shippingAddress = shippingAddress;
    }

    public String getExpressCompany() {
        return expressCompany;
    }

    public void setExpressCompany(String expressCompany) {
        this.expressCompany = expressCompany;
    }

    public LocalDateTime getServiceTime() {
        return serviceTime;
    }

    public void setServiceTime(LocalDateTime serviceTime) {
        this.serviceTime = serviceTime;
    }

    public Boolean getIsVipCard() {
        return isVipCard;
    }

    public void setIsVipCard(Boolean vipCard) {
        isVipCard = vipCard;
    }

    public DiscountRule getDiscount() {
        return discount;
    }

    public void setDiscount(DiscountRule discount) {
        this.discount = discount;
    }


    public Boolean getShowTakePlace() {
        return isShowTakePlace;
    }

    public void setShowTakePlace(Boolean showTakePlace) {
        isShowTakePlace = showTakePlace;
    }

    public Long getRefundCount() {
        return refundCount;
    }

    public void setRefundCount(Long refundCount) {
        this.refundCount = refundCount;
    }

    public Double getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(Double refundAmount) {
        this.refundAmount = refundAmount;
    }

    public Double getRefundBonus() {
        return refundBonus;
    }

    public void setRefundBonus(Double refundBonus) {
        this.refundBonus = refundBonus;
    }

    public String getGiftRemark() {
        return giftRemark;
    }

    public void setGiftRemark(String giftRemark) {
        this.giftRemark = giftRemark;
    }

    public static class Coupon {
        private Long iD;
        private String vCode;
        private Integer couponStatus;
        private String codeUrl;

        public Long getiD() {
            return iD;
        }

        public void setiD(Long iD) {
            this.iD = iD;
        }

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }

        public Integer getCouponStatus() {
            return couponStatus;
        }

        public void setCouponStatus(Integer couponStatus) {
            this.couponStatus = couponStatus;
        }

        public String getCodeUrl() {
            return codeUrl;
        }

        public void setCodeUrl(String codeUrl) {
            this.codeUrl = codeUrl;
        }
    }

    public static class DiscountRule {
        private Long iD;
        private String name;
        private String discountID;
        private String icon;
        private Double bonus;
        private Double price;
        private Boolean isVipCard;

        public Long getiD() {
            return iD;
        }

        public void setiD(Long iD) {
            this.iD = iD;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getDiscountID() {
            return discountID;
        }

        public void setDiscountID(String discountID) {
            this.discountID = discountID;
        }

        public String getIcon() {
            return icon;
        }

        public void setIcon(String icon) {
            this.icon = icon;
        }

        public Double getBonus() {
            return bonus;
        }

        public void setBonus(Double bonus) {
            this.bonus = bonus;
        }

        public Double getPrice() {
            return price;
        }

        public void setPrice(Double price) {
            this.price = price;
        }

        public Boolean getIsVipCard() {
            return isVipCard;
        }

        public void setIsVipCard(Boolean vipCard) {
            isVipCard = vipCard;
        }
    }
    public  static  class GiftCoupon{
        private String cardVoucherRealID;
        private Integer count;

        public String getCardVoucherRealID() {
            return cardVoucherRealID;
        }

        public void setCardVoucherRealID(String cardVoucherRealID) {
            this.cardVoucherRealID = cardVoucherRealID;
        }

        public Integer getCount() {
            return count;
        }

        public void setCount(Integer count) {
            this.count = count;
        }
    }
}
