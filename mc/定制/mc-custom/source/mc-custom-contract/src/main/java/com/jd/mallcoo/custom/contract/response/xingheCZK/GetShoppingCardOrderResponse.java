package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetShoppingCardOrderResponse {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 提货卡信息 ID（）
     */
    @ApiModelProperty(value = "提货卡活动ID")
    private long cardActivityID;

    @ApiModelProperty(value = "提货卡活动编码")
    private String cardActivityNo;

    @ApiModelProperty(value = "提货卡名称")
    private String cardName;

    @ApiModelProperty(value = "提货卡标题")
    private String cardActivityTitle;

    @ApiModelProperty(value = "提货卡标题")
    private String cardActivitySubTitle;

    @ApiModelProperty(value = "卡样图片地址")
    private String cardImage;

    @ApiModelProperty(value = "卡样详情图片地址")
    private String cardDetailImage;

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "交易单号 支付单ID")
    private String payOrderID;

    @ApiModelProperty(value = "支付平台交易号")
    private String paymentPlatformTradeNo;

    @ApiModelProperty(value = "UserID")
    private long userID;

    @ApiModelProperty(value = "购买卡面额")
    private String displayAmount;

    @ApiModelProperty(value = "赠金")
    private String expansionAmount;

    @ApiModelProperty(value = "提货卡售价")
    private String salesAmount;

    @ApiModelProperty(value = "张数")
    private Integer num;

    @ApiModelProperty(value = "实付金额")
    private Double payAmount;

    @ApiModelProperty(value = "支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime payTime;

    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime useStartTime;

    @ApiModelProperty(value = "卡使用有效期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private  LocalDateTime useEndTime;


    /**
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "已取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     */
    @ApiModelProperty(value = "支付状态  0,待支付 ； 1,已取消 ； 2,缴费失败 ； 3,缴费成功 ；4,制卡失败；5,制卡失败 退款成功")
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
     * 提货卡类型
     * 0：主卡充值
     * 1: COCO提货卡
     * 2: 品类提货卡
     */
    @ApiModelProperty(value = "提货卡类型* 0: 主卡充值  * 1: COCO提货卡 * 2：品类提货卡")
    private int cardType;


    //region 发票相关
    /**
     * 申请发票编号
     */
    @ApiModelProperty(value = "申请发票编号")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @ApiModelProperty(value = "开票状态")
    private Integer invoiceStatus;

    //endregion


    //region 抵扣-优惠信息
    /**
     * 抵扣 状态
     * 0: 待使用 抵扣
     * 1：抵扣成功
     * 2：订单退款-撤销抵扣
     */
    @ApiModelProperty(value = "抵扣 状态")
    private Integer deductionStatus;

    /**
     * 订单金额
     */
    @ApiModelProperty(value = "订单金额")
    private BigDecimal orderAmount;

    /**
     * 优惠金额
     */
    @ApiModelProperty(value = "抵扣金额")
    private BigDecimal deductionAmount;

    //endregion

    //region 奖励信息
    /**
     * 奖励 状态
     * -1：无奖励
     * 0: 待发放奖励
     * 1：奖励发放成功
     * 2：奖励部分发放成功
     * 3：奖励发放失败
     * 4：订单退款 - 撤销奖励
     */
    @ApiModelProperty(value = "奖励 状态")
    private Integer rewardStatus;

    //endregion


    public Integer getDeductionStatus() {
        return deductionStatus;
    }

    public void setDeductionStatus(Integer deductionStatus) {
        this.deductionStatus = deductionStatus;
    }

    public BigDecimal getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(BigDecimal orderAmount) {
        this.orderAmount = orderAmount;
    }

    public BigDecimal getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(BigDecimal deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public Integer getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(Integer rewardStatus) {
        this.rewardStatus = rewardStatus;
    }


    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        this.invoiceStatus = invoiceStatus;
    }

    public String getExpansionAmount() {
        return expansionAmount;
    }

    public void setExpansionAmount(String expansionAmount) {
        this.expansionAmount = expansionAmount;
    }

    public String getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(String salesAmount) {
        this.salesAmount = salesAmount;
    }

    @ApiModelProperty(value = "购卡等级")
    private String cardTitle;

    public String getCardActivityTitle() {
        return cardActivityTitle;
    }

    public void setCardActivityTitle(String cardActivityTitle) {
        this.cardActivityTitle = cardActivityTitle;
    }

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

    public String getCardActivitySubTitle() {
        return cardActivitySubTitle;
    }

    public void setCardActivitySubTitle(String cardActivitySubTitle) {
        this.cardActivitySubTitle = cardActivitySubTitle;
    }

    public String getCardImage() {
        return cardImage;
    }

    public void setCardImage(String cardImage) {
        this.cardImage = cardImage;
    }

    public String getCardDetailImage() {
        return cardDetailImage;
    }

    public void setCardDetailImage(String cardDetailImage) {
        this.cardDetailImage = cardDetailImage;
    }

    /**
     * 提货卡信息
     */
    public static class CardInfoModel {

        /**
         * 猫酷方卡唯一编号 订单编号_1 eg:"10008000001_1""10008000001_2""10008000001_3"
         */
        @ApiModelProperty(value = "StoreCardOrderNo")
        private String storeCardOrderNo;

        /**
         * 活动提货卡号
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
