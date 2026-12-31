package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 星河 提货卡订单
 */
@Document(collection = "XHStoredOrder")
public class XHStoredOrder extends BaseIDEntity {
    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 交易类型
     * 0：主卡充值-优惠充值
     * 1：COCO提货卡
     * 2：品类提货卡
     * 3：主卡充值-赠金充值
     */
    @Field(value = "CardType")
    private Integer cardType;


    /**
     * 提货卡活动 ID
     */
    @Field(value = "CardActivityID")
    private long cardActivityID;
    /**
     * 提货卡活动
     */
    @Field(value = "CardActivityNo")
    private String cardActivityNo;

    /**
     * 活动名称
     */
    @Field(value = "CardActivityTitle")
    private String cardActivityTitle;

    /**
     * 提货卡商品ID，星河关联唯一值
     */
    @Field(value = "CardProductID")
    private String cardProductID;

    /**
     * 提货卡商品Bin ID，星河关联唯一值
     */
    @Field(value = "ProductBinID")
    private String productBinID;


    /**
     * 姓名登记记录编号
     */
    @Field(value = "RegistrationNo")
    private String registrationNo;

    /**
     * 提货卡名称
     */
    @Field(value = "CardName")
    private String cardName;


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
     * 猫酷会员卡号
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
     * 膨胀金 赠金
     */
    @Field(value = "ExpansionAmount")
    private BigDecimal expansionAmount;

    /**
     * 提货卡售价(元）
     */
    @Field(value = "SalesAmount")
    private BigDecimal salesAmount;

    /**
     * 实付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     * 充值优惠金额 = （膨胀金优惠  或者  优惠价优惠）赠金
     */
    @Field(value = "RechargePromotion")
    private BigDecimal rechargePromotion;
    /**
     * 购卡 优惠金额
     * 膨胀金 = 折扣优惠 赠金
     */
    @Field(value = "PurchasePromotion")
    private BigDecimal purchasePromotion;

    /**
     * 张数
     */
    @Field(value = "Num")
    private Integer num;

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
     * 支付状态 PayStatusEnum
     * 0, "待支付"
     * 1, "已取消"
     * 2, "缴费失败"
     * 3, "缴费成功"
     * 4, "缴费成功，制卡失败" （退款状态 只针对缴费成功 制卡失败，自动退款）;
     * 5, "退款成功"
     * 6, "退款失败"
     * 7, "处理中" //2024-05-21 缴费成功，制卡超时 == 处理中
     */
    @Field(value = "OrderStatus")
    private Integer orderStatus;

    /**
     * 处理中订单，重试次数
     */
    @Field(value = "RetryNum")
    private Integer retryNum;

    /**
     * 处理中订单，重试时间
     */
    @Field(value = "RetryTime")
    private LocalDateTime retryTime;

    @Field(value = "CardInfoList")
    private List<CardInfoModel> cardInfoList;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog>  logs;

    /**
     * 适用商户
     */
    @Field(value = "ShopInfoList")
    private List<ShopInfoV2> shopInfoList;

    //region 发票相关
    /**
     * 申请发票编号
     */
    @Field(value = "InvoiceNo")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @Field(value = "InvoiceStatus")
    private Integer invoiceStatus;

    //endregion


    //region 抵扣-优惠信息
    /**
     * 抵扣 状态
     * 0: 待使用 抵扣
     * 1：抵扣成功
     * 2：订单退款-撤销抵扣
     */
    @Field(value = "DeductionStatus")
    private Integer deductionStatus;

    /**
     * 订单金额
     */
    @Field(value = "OrderAmount")
    private BigDecimal orderAmount;

    /**
     * 优惠金额 == 权益抵扣金额
     */
    @Field(value = "DeductionAmount")
    private BigDecimal deductionAmount;

    /**
     * 优惠类型
     * 1：积分
     * 2：券
     * 3：积分 + 券
     */
    @Field(value = "Type")
    private Integer type;

    //endregion

    //region 奖励信息
    /**
     * 奖励 状态
     * -1：无奖励
     * 0: 待发放奖励
     * 10: 奖励发放中
     * 1：奖励发放成功
     * 2：奖励部分发放成功
     * 3：奖励发放失败
     * 4：订单退款 - 撤销奖励
     */
    @Field(value = "RewardStatus")
    private Integer rewardStatus;

    //endregion


    public Integer getRetryNum() {
        return retryNum;
    }

    public void setRetryNum(Integer retryNum) {
        this.retryNum = retryNum;
    }

    public LocalDateTime getRetryTime() {
        return retryTime;
    }

    public void setRetryTime(LocalDateTime retryTime) {
        this.retryTime = retryTime;
    }

    public BigDecimal getRechargePromotion() {
        return rechargePromotion;
    }

    public void setRechargePromotion(BigDecimal rechargePromotion) {
        this.rechargePromotion = rechargePromotion;
    }

    public BigDecimal getPurchasePromotion() {
        return purchasePromotion;
    }

    public void setPurchasePromotion(BigDecimal purchasePromotion) {
        this.purchasePromotion = purchasePromotion;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getProductBinID() {
        return productBinID;
    }

    public void setProductBinID(String productBinID) {
        this.productBinID = productBinID;
    }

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

    public BigDecimal getSalesAmount() {
        return salesAmount;
    }

    public void setSalesAmount(BigDecimal salesAmount) {
        this.salesAmount = salesAmount;
    }

    public String getCardActivityTitle() {
        return cardActivityTitle;
    }

    public void setCardActivityTitle(String cardActivityTitle) {
        this.cardActivityTitle = cardActivityTitle;
    }

    public String getRegistrationNo() {
        return registrationNo;
    }

    public void setRegistrationNo(String registrationNo) {
        this.registrationNo = registrationNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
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

    public String getCardProductID() {
        return cardProductID;
    }

    public void setCardProductID(String cardProductID) {
        this.cardProductID = cardProductID;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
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

    public BigDecimal getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(BigDecimal displayAmount) {
        this.displayAmount = displayAmount;
    }

    public BigDecimal getExpansionAmount() {
        return expansionAmount;
    }

    public void setExpansionAmount(BigDecimal expansionAmount) {
        this.expansionAmount = expansionAmount;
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

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public List<ShopInfoV2> getShopInfoList() {
        return shopInfoList;
    }

    public void setShopInfoList(List<ShopInfoV2> shopInfoList) {
        this.shopInfoList = shopInfoList;
    }

    /**
     * 提货卡信息
     */
    public static class CardInfoModel {

        /**
         * 制卡后，获得-提货卡号 （充值操作时：充值卡号）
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
