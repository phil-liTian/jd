package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Document(collection = "TuanShareDetail")
public class TuanShareDetail extends NoIncBaseEntity {
    /**
     * 商场Id
     */
    @Field("MallId")
    private long mallId;

    /**
     * 团购Id
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 支付中心订单号
     */
    @Field("PayOrderId")
    private String payOrderId;

    /**
     * 团购订单编号
     */
    @Field("TuanOrderId")
    private String tuanOrderId;

    /**
     * 团购订单明细单号
     */
    @Field("TuanOrderItemId")
    private String tuanOrderItemId;

    /**
     * 团购分账单号
     */
    @Field("TuanShareOrderId")
    private String tuanShareOrderId;

    /**
     * 支付中心分账单号
     */
    @Field("PayShareOrderId")
    private String payShareOrderId;

    /**
     * 第三方交易单号
     */
    @Field("TransactionId")
    private String transactionId;

    /**
     * 渠道分账单号
     */
    @Field("ChannelShareOrderId")
    private String channelShareOrderId;

    /**
     * 核销商户Id
     */
    @Field("ShopId")
    private long shopId;

    /**
     * 商户分账金额(分)
     */
    @Field("ShareAmount")
    private long shareAmount;

    /**
     * 分账收款方名称
     */
    @Field("SharePayeeName")
    private String sharePayeeName;

    /**
     * 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
     */
    @Field("MallCommissionRate")
    private BigDecimal mallCommissionRate;

    /**
     * 支付中心商场抽佣账号Id
     */
    @Field("MallCommissionMchId")
    private long mallCommissionMchId;

    /**
     * 商场抽佣金额(分)
     */
    @Field("MallCommissionAmount")
    private long mallCommissionAmount;

    /**
     * 券单价（分）
     */
    @Field("CouponAmount")
    private long couponAmount;

    /**
     * 投放Id
     */
    @Field("CouponPutId")
    private long couponPutId;

    /**
     * 卡券Id
     */
    @Field("CouponId")
    private long couponId;

    /**
     * 券名称
     */
    @Field("CouponName")
    private String couponName;

    /**
     * 券模板编号
     */
    @Field("CouponRuleNo")
    private String couponRuleNo;

    /**
     * 卡券规则Id
     */
    @Field("CVRID")
    private long cvrId;

    /**
     * 买家Id
     */
    @Field("UserId")
    private long userId;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 买家手机
     */
    @Field("UserMobile")
    private String userMobile;

    /**
     * 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
     */
    @Field("ShareStatus")
    private Integer shareStatus;

    /**
     * 提现状态： 1：不可提现，2：可提现
     */
    @Field("WithdrawStatus")
    private Integer withdrawStatus;

    /**
     * 券状态
     */
    @Field("CouponStatus")
    private Integer couponStatus;

    /**
     * 下单时间
     */
    @Field("OrderTime")
    private LocalDateTime orderTime;

    /**
     * 支付时间
     */
    @Field("PayTime")
    private LocalDateTime payTime;

    /**
     * 分账完成时间
     */
    @Field("ShareSuccessTime")
    private LocalDateTime shareSuccessTime;

    /**
     * 核销时间
     */
    @Field("UseTime")
    private LocalDateTime useTime;

    /**
     * 订单名称
     */
    @Field("OrderName")
    private String orderName;

    /**
     * 支付渠道
     */
    @Field("Channel")
    private int channel;

    /**
     * 订单商品Id
     */
    @Field("OrderGoodInfoId")
    private long orderGoodInfoId;

    /**
     * 商品Id
     */
    @Field("GoodInfoId")
    private long goodInfoId;

    /**
     * 核销类型
     */
    @Field("VerificationType")
    private Integer verificationType;

    /**
     * 错误日志
     */
    @Field("ErrMsg")
    private String errMsg;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getTuanOrderId() {
        return tuanOrderId;
    }

    public void setTuanOrderId(String tuanOrderId) {
        this.tuanOrderId = tuanOrderId;
    }

    public String getTuanOrderItemId() {
        return tuanOrderItemId;
    }

    public void setTuanOrderItemId(String tuanOrderItemId) {
        this.tuanOrderItemId = tuanOrderItemId;
    }

    public String getTuanShareOrderId() {
        return tuanShareOrderId;
    }

    public void setTuanShareOrderId(String tuanShareOrderId) {
        this.tuanShareOrderId = tuanShareOrderId;
    }

    public String getPayShareOrderId() {
        return payShareOrderId;
    }

    public void setPayShareOrderId(String payShareOrderId) {
        this.payShareOrderId = payShareOrderId;
    }

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public String getChannelShareOrderId() {
        return channelShareOrderId;
    }

    public void setChannelShareOrderId(String channelShareOrderId) {
        this.channelShareOrderId = channelShareOrderId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public long getShareAmount() {
        return shareAmount;
    }

    public void setShareAmount(long shareAmount) {
        this.shareAmount = shareAmount;
    }

    public String getSharePayeeName() {
        return sharePayeeName;
    }

    public void setSharePayeeName(String sharePayeeName) {
        this.sharePayeeName = sharePayeeName;
    }

    public BigDecimal getMallCommissionRate() {
        return mallCommissionRate;
    }

    public void setMallCommissionRate(BigDecimal mallCommissionRate) {
        this.mallCommissionRate = mallCommissionRate;
    }

    public long getMallCommissionMchId() {
        return mallCommissionMchId;
    }

    public void setMallCommissionMchId(long mallCommissionMchId) {
        this.mallCommissionMchId = mallCommissionMchId;
    }

    public long getMallCommissionAmount() {
        return mallCommissionAmount;
    }

    public void setMallCommissionAmount(long mallCommissionAmount) {
        this.mallCommissionAmount = mallCommissionAmount;
    }

    public long getCouponAmount() {
        return couponAmount;
    }

    public void setCouponAmount(long couponAmount) {
        this.couponAmount = couponAmount;
    }

    public long getCouponPutId() {
        return couponPutId;
    }

    public void setCouponPutId(long couponPutId) {
        this.couponPutId = couponPutId;
    }

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public long getCvrId() {
        return cvrId;
    }

    public void setCvrId(long cvrId) {
        this.cvrId = cvrId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public Integer getShareStatus() {
        return shareStatus;
    }

    public void setShareStatus(Integer shareStatus) {
        this.shareStatus = shareStatus;
    }

    public Integer getWithdrawStatus() {
        return withdrawStatus;
    }

    public void setWithdrawStatus(Integer withdrawStatus) {
        this.withdrawStatus = withdrawStatus;
    }

    public Integer getCouponStatus() {
        return couponStatus;
    }

    public void setCouponStatus(Integer couponStatus) {
        this.couponStatus = couponStatus;
    }

    public LocalDateTime getOrderTime() {
        return orderTime;
    }

    public void setOrderTime(LocalDateTime orderTime) {
        this.orderTime = orderTime;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public LocalDateTime getShareSuccessTime() {
        return shareSuccessTime;
    }

    public void setShareSuccessTime(LocalDateTime shareSuccessTime) {
        this.shareSuccessTime = shareSuccessTime;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public String getOrderName() {
        return orderName;
    }

    public void setOrderName(String orderName) {
        this.orderName = orderName;
    }

    public int getChannel() {
        return channel;
    }

    public void setChannel(int channel) {
        this.channel = channel;
    }

    public long getOrderGoodInfoId() {
        return orderGoodInfoId;
    }

    public void setOrderGoodInfoId(long orderGoodInfoId) {
        this.orderGoodInfoId = orderGoodInfoId;
    }

    public long getGoodInfoId() {
        return goodInfoId;
    }

    public void setGoodInfoId(long goodInfoId) {
        this.goodInfoId = goodInfoId;
    }

    public Integer getVerificationType() {
        return verificationType;
    }

    public void setVerificationType(Integer verificationType) {
        this.verificationType = verificationType;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }
}