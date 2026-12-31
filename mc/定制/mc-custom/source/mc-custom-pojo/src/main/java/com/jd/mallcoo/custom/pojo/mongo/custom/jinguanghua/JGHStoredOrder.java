package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 金光华 - 储值卡 - 订单
 */
@Document(collection = "JGHStoredOrder")
public class JGHStoredOrder extends BaseIDEntity {

    /**
     * 储值卡活动 ID（JGHStoredValueCard 表ID）
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;
    /**
     * 储值卡活动 ID（JGHStoredValueCard 表ID）
     */
    @Field(value = "CardActivityNo")
    private String cardActivityNo;

    /**
     * 储值卡活动名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 交易单号 支付单ID
     */
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 支付平台交易号
     */
    @Field(value = "PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    /**
     * 用户会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 新增记录 会员卡级信息
     */
    @Field(value = "CardTitle")
    private String cardTitle;
    @Field(value = "CardCode")
    private String cardCode;

    @Field("CardTypeID")
    private Integer cardTypeID;
    @Field(value = "CardLevel")
    private long cardLevel;

    /**
     * 购买卡面额
     */
    @Field(value = "DisplayAmount")
    private BigDecimal displayAmount;

    /**
     * 张数
     */
    @Field(value = "Num")
    private Integer num;

    /**
     * 实付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    @Field(value = "PayChannel")
    private Integer payChannel;

    /**
     * 支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 卡使用有效期
     */
    @Field(value = "UseStartTime")
    private LocalDateTime useStartTime;
    /**
     * 卡使用有效期
     */
    @Field(value = "UseEndTime")
    private  LocalDateTime useEndTime;


    /**
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "超时取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     * 4, "缴费成功，制卡失败" （退款状态 只针对缴费成功 制卡失败，自动退款）;后定义为 制卡中 状态；
     * 5, "退款成功"
     * 6, "退款失败"
     */
    @Field(value = "OrderStatus")
    private Integer orderStatus;

    @Field(value = "cardInfoList")
    private List<CardInfoModel> cardInfoList;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;

    /**
     * 储值卡类型
     * 0: 现金购买
     * 1: 积分购买
     */
    @Field(value = "CardType")
    private int cardType;

    /**
     * 适用商户
     * 订单信息，新增字段
     */
    @Field(value = "ShopInfoList")
    private List<ShopInfoV2> shopInfoList;

    /// <summary>
    /// 版本号
    /// </summary>
    @Field(value = "Version")
    private Integer version;

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
    }

    public List<ShopInfoV2> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    public long getCardActivityID() {
        return cardActivityID;
    }

    public void setCardActivityID(long cardActivityID) {
        this.cardActivityID = cardActivityID;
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

    public String getCardActivityNo() {
        return cardActivityNo;
    }

    public void setCardActivityNo(String cardActivityNo) {
        this.cardActivityNo = cardActivityNo;
    }

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }


    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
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

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public int getCardType() {
        return cardType;
    }

    public void setCardType(int cardType) {
        this.cardType = cardType;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public long getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(long cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    /**
     * 储值卡信息
     */
    public static class CardInfoModel {

        /**
         * 猫酷方卡唯一编号(订单号_张数) 订单编号_1 eg:"10008000001_1""10008000001_2""10008000001_3"
         */
        @Field(value = "StoreCardOrderNo")
        private String storeCardOrderNo;

        /**
         * 制卡后，获得-储值卡号
         */
        @Field(value = "StoreCardNo")
        private String storeCardNo;

        /**
         * 退款状态
         * 2 退款中
         * 1 退款成功
         * 3 退款失败
         * 4 退卡成功
         */
        @Field(value = "RefundStatus")
        private int refundStatus;

        /**
         * 业务 退款单号
         */
        @Field(value = "RefundOrderNo")
        private String refundOrderNo;

        /**
         * 支付中心 退款ID
         */
        @Field(value = "RefundOrderID")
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

        public String getRefundOrderNo() {
            return refundOrderNo;
        }

        public void setRefundOrderNo(String refundOrderNo) {
            this.refundOrderNo = refundOrderNo;
        }

        public String getRefundOrderID() {
            return refundOrderID;
        }

        public void setRefundOrderID(String refundOrderID) {
            this.refundOrderID = refundOrderID;
        }
    }


}
