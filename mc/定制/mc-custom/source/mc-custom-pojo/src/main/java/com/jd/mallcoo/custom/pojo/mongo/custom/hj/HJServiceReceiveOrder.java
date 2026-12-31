package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
/**
 * 物品领取订单
 * 礼品包装订单
 */
@Document(collection = "HJServiceReceiveOrder")
public class HJServiceReceiveOrder extends BaseIDEntity {

    /**
     * 配置类型 ServiceTypeEnum
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;


    /// <summary>
    /// 退款ID
    /// </summary>
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /// <summary>
    /// 支付单ID
    /// </summary>
    @Field(value = "PayOrderID")
    private String payOrderID;

    /// <summary>
    /// 支付平台交易号
    /// </summary>
    @Field(value = "PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /// <summary>
    /// 会员卡号
    /// </summary>
    @Field(value = "CardNo")
    private String cardNo;//

    /// <summary>
    /// 会员卡级
    /// </summary>
    @Field(value = "MemberCardInfo")
    private MemberCardReceiveModel memberCardInfo;//

    /// <summary>
    /// 手机号
    /// </summary>
    @Field(value = "Mobile")
    private String mobile;//

    /// <summary>
    /// UID
    /// </summary>
    @Field(value = "UserID")
    private Long userID;//

    /**
     * 领取物品 ID
     */
    @Field(value = "ItemID")
    private Long itemID;

    /**
     * 领取物品名称
     */
    @Field(value = "ItemName")
    private String itemName;

    /**
     * 领取数量
     */
    @Field(value = "Num")
    private Integer num;

    /**
     * 领取点
     */
    @Field(value = "Address")
    private String address;

    /**
     * 领取点
     */
    @Field(value = "AddressInfo")
    private ReceiveAddressModel addressInfo;

    /**
     * 服务详情
     */
    @Field(value = "ItemRemark")
    private String itemRemark;

    /**
     * 券相关信息
     */
    @Field(value = "CouponInfoModel")
    private List<ReceiveOrderCouponInfoModel> couponInfoList;

    /**
     * 支付金额
     */
    @Field(value = "PayAmount")
    private Double payAmount;

    /**
     * 支付积分
     */
    @Field(value = "PayBonus")
    private Double payBonus;

    /**
     * 支付类型 ServicePayTypeEnum- 1:钱、2:积分
     */
    @Field(value = "PayType")
    private Integer payType;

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
     * 支付状态 ServiceOrderPayStatusEnum
     */
    @Field(value = "OrderStatus")
    private Integer orderStatus;


    /**
     * 退款状态 ServiceOrderRefundStatusEnum
     */
    @Field(value = "OrderRefundStatus")
    private Integer orderRefundStatus;


    /**
     * -3:回退积分失败
     * -2:扣减积分超时
     * -1:扣减失败
     * 0:未扣减
     * 1:扣减成功
     * 2:回退积分成功
     * 积分扣费状态
     */
    @Field(value = "ReduceFeeStatus")
    private Integer reduceFeeStatus;


    /**
     * 支付完成，发券成功时间
     */
    @Field(value = "SuccessTime")
    private LocalDateTime successTime;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public MemberCardReceiveModel getMemberCardInfo() {
        return memberCardInfo;
    }

    public void setMemberCardInfo(MemberCardReceiveModel memberCardInfo) {
        this.memberCardInfo = memberCardInfo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Long getItemID() {
        return itemID;
    }

    public void setItemID(Long itemID) {
        this.itemID = itemID;
    }

    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public ReceiveAddressModel getAddressInfo() {
        return addressInfo;
    }

    public void setAddressInfo(ReceiveAddressModel addressInfo) {
        this.addressInfo = addressInfo;
    }

    public String getItemRemark() {
        return itemRemark;
    }

    public void setItemRemark(String itemRemark) {
        this.itemRemark = itemRemark;
    }

    public List<ReceiveOrderCouponInfoModel> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<ReceiveOrderCouponInfoModel> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }

    public Double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(Double payAmount) {
        this.payAmount = payAmount;
    }

    public Double getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Double payBonus) {
        this.payBonus = payBonus;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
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

    public Integer getOrderRefundStatus() {
        return orderRefundStatus;
    }

    public void setOrderRefundStatus(Integer orderRefundStatus) {
        this.orderRefundStatus = orderRefundStatus;
    }

    public LocalDateTime getSuccessTime() {
        return successTime;
    }

    public void setSuccessTime(LocalDateTime successTime) {
        this.successTime = successTime;
    }

    public List<OperateLog> getLogs() {
        if(logs==null){
            logs=new ArrayList<>();
        }
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public Integer getReduceFeeStatus() {
        return reduceFeeStatus;
    }

    public void setReduceFeeStatus(Integer reduceFeeStatus) {
        this.reduceFeeStatus = reduceFeeStatus;
    }
}
