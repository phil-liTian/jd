package com.jd.mallcoo.custom.contract.response.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetStoredCardOrderResponse {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 储值卡信息 ID（）
     */
    @ApiModelProperty(value = "储值卡活动ID")
    private long cardActivityID;

    @ApiModelProperty(value = "储值卡活动编码")
    private String cardActivityNo;

    @ApiModelProperty(value = "储值卡名称")
    private String cardName;

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    /**
     * 交易单号 支付单ID
     */
    @ApiModelProperty(value = "交易单号 支付单ID")
    private String payOrderID;

    /**
     * 支付平台交易号
     */
    @ApiModelProperty(value = "支付平台交易号")
    private String paymentPlatformTradeNo;

    /**
     * UserID
     */
    @ApiModelProperty(value = "UserID")
    private long userID;

    /**
     * 购买卡面额
     */
    @ApiModelProperty(value = "购买卡面额")
    private String displayAmount;

    /**
     * 张数
     */
    @ApiModelProperty(value = "张数")
    private Integer num;

    /**
     * 实付金额
     */
    @ApiModelProperty(value = "实付金额")
    private Double payAmount;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime payTime;

    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime useStartTime;
    /**
     * 卡使用有效期
     */
    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime useEndTime;


    /**
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "超时取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     */
    @ApiModelProperty(value = "支付状态  0,待支付 ； 1,超时取消 ； 2,缴费失败 ； 3,缴费成功 ；4,制卡失败；5,制卡失败 退款成功")
    private Integer orderStatus;

    @ApiModelProperty(value = "购卡信息")
    private List<CardInfoModel> cardInfoList;

    @ApiModelProperty(value = "下单时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "支付截止时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime paymentDeadline;

    /**
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @ApiModelProperty(value = "储值卡类型* 0: 现金购买  * 1: 积分购买")
    private int cardType;

    @ApiModelProperty(value = "购卡等级")
    private String cardTitle;

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
    }

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(String displayAmount) {
        this.displayAmount = displayAmount;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public Double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(Double payAmount) {
        this.payAmount = payAmount;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public LocalDateTime getUseStartTime() {
        return useStartTime;
    }

    public void setUseStartTime(LocalDateTime useStartTime) {
        this.useStartTime = useStartTime;
    }

    public LocalDateTime getUseEndTime() {
        return useEndTime;
    }

    public void setUseEndTime(LocalDateTime useEndTime) {
        this.useEndTime = useEndTime;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public List<CardInfoModel> getCardInfoList() {
        return cardInfoList;
    }

    public void setCardInfoList(List<CardInfoModel> cardInfoList) {
        this.cardInfoList = cardInfoList;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        this.paymentDeadline = this.createTime.plusMinutes(15);
    }

    public LocalDateTime getPaymentDeadline() {
        return paymentDeadline;
    }

    public void setPaymentDeadline(LocalDateTime paymentDeadline) {
        this.paymentDeadline = paymentDeadline;
    }

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        this.cardType = cardType;
    }

    /**
     * 储值卡信息
     */
    public static class CardInfoModel {

        /**
         * 猫酷方卡唯一编号 订单编号_1 eg:"10008000001_1""10008000001_2""10008000001_3"
         */
        @ApiModelProperty(value = "StoreCardOrderNo")
        private String storeCardOrderNo;

        /**
         * 活动储值卡号
         */
        @ApiModelProperty(value = "StoreCardNo")
        private String storeCardNo;

        /**
         * 退款状态
         * 2 退款中
         * 1 退款成功
         * 3 退款失败
         */
        @ApiModelProperty(value = "RefundStatus")
        private int refundStatus;

        /**
         * 退款状态
         * 2 退款中
         * 1 退款成功
         * 3 退款失败
         */
        @ApiModelProperty(value = "RefundStatus")
        private String refundStatusStr;

        /**
         * 支付中心 退款ID
         */
        @ApiModelProperty(value = "RefundOrderID")
        private String refundOrderID;

        public String getStoreCardOrderNo() {
            return storeCardOrderNo;
        }

        public void setStoreCardOrderNo(String storeCardOrderNo) {
            this.storeCardOrderNo = storeCardOrderNo;
        }

        public String getStoreCardNo() {
            return storeCardNo;
        }

        public void setStoreCardNo(String storeCardNo) {
            this.storeCardNo = storeCardNo;
        }

        public int getRefundStatus() {
            return refundStatus;
        }

        public void setRefundStatus(int refundStatus) {
            this.refundStatus = refundStatus;
        }

        public String getRefundOrderID() {
            return refundOrderID;
        }

        public void setRefundOrderID(String refundOrderID) {
            this.refundOrderID = refundOrderID;
        }

        public String getRefundStatusStr() {
            if(refundStatus == 1)
                return  "退款成功";
            else if(refundStatus == 2)
                return  "退款中";
            else if(refundStatus == 3)
                return  "退款失败";
            return "";
        }

        public void setRefundStatusStr(String refundStatusStr) {
            this.refundStatusStr = refundStatusStr;
        }
    }


}
