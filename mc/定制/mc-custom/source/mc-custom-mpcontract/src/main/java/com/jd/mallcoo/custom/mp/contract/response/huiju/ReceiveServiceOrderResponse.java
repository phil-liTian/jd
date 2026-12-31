package com.jd.mallcoo.custom.mp.contract.response.huiju;


import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 物品领取订单
 * 礼品包装订单
 */
public class ReceiveServiceOrderResponse {


    /**
     * ID
     */
    @ApiModelProperty(value = "ID")
    @ExcelAttribute(order = 1, headerName = "记录ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    @ExcelAttribute(order = 2, headerName = "订单编号")
    private String orderNo;


    /// <summary>
    /// 退款ID
    /// </summary>
    @ApiModelProperty(value = "退款ID")
    private String refundOrderID;

    /// <summary>
    /// 支付单ID
    /// </summary>
    @ApiModelProperty(value = "支付单ID")
    private String payOrderID;

    /// <summary>
    /// 支付平台交易号
    /// </summary>
    @ApiModelProperty(value = "支付平台交易号")
    private String paymentPlatformTradeNo;

    /// <summary>
    /// 会员卡号
    /// </summary>
    @ApiModelProperty(value = "会员卡号")
    @ExcelAttribute(order = 5, headerName = "会员卡号")
    private String cardNo;//

    /// <summary>
    /// 会员卡级
    /// </summary>
    @ApiModelProperty(value = "会员卡级信息")
    private MemberCardReceiveModel memberCardInfo;//

    @ExcelAttribute(order = 4, headerName = "会员卡级信息")
    private String memberCardInfoStr;//

    /// <summary>
    /// 手机号
    /// </summary>
    @ApiModelProperty(value = "手机号")
    @ExcelAttribute(order = 6, headerName = "手机号")
    private String mobile;//

    /// <summary>
    /// UID
    /// </summary>
    @ApiModelProperty(value = "UserID")
    private Long userID;//

    /**
     * 领取物品 ID
     */
    @ApiModelProperty(value = "领取物品 ID")
    private Long itemID;

    /**
     * 领取物品名称
     */
    @ApiModelProperty(value = "领取物品名称")
    @ExcelAttribute(order = 3, headerName = "领取物品名称")
    private String itemName;

    /**
     * 领取数量
     */
    @ApiModelProperty(value = "领取数量")
    @ExcelAttribute(order = 7, headerName = "领取数量")
    private Integer num;

    /**
     * 领取地址
     */
    @ApiModelProperty(value = "领取地址")
    @ExcelAttribute(order = 8, headerName = "领取地址")
    private String address;

    /**
     * 领取点
     */
    @ApiModelProperty(value = "领取点")
    private ReceiveAddressModel addressInfo;

    /**
     * 服务详情
     */
    @ApiModelProperty(value = "服务详情")
    private String itemRemark;

    /**
     * 券相关信息
     */
    @ApiModelProperty(value = "券相关信息")
    private List<ReceiveOrderCouponInfoModel> couponInfoList;

    /**
     * 支付金额
     */
    @ApiModelProperty(value = "支付金额")
    private Double payAmount;

    /**
     * 支付积分
     */
    @ApiModelProperty(value = "支付积分")
    private Double payBonus;

    /**
     * 支付金额
     */
    @ExcelAttribute(order = 9, headerName = "支付金额")
    private Double payStr;

    /**
     * 支付类型- 1:钱、2:积分 ServicePayTypeEnum
     */
    @ApiModelProperty(value = "支付类型")
    private Integer payType;

    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    @ApiModelProperty(value = "支付渠道")
    private Integer payChannel;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    private LocalDateTime payTime;

    /**
     * 订单状态 ServiceOrderPayStatusEnum
     */
    @ApiModelProperty(value = "订单状态")
    private Integer orderStatus;

    /**
     * 订单退款状态
     */
    @ApiModelProperty(value = "订单退款状态")
    private Integer orderRefundStatus;

    /**
     * 支付时间
     */
    @ApiModelProperty("支付时间")
    @ExcelAttribute(order = 14, headerName = "支付时间")
    private String payTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    @ExcelAttribute(order = 13, headerName = "记录创建时间")
    private String createTimeStr;

    /**
     * 记录更新时间
     */
    @ApiModelProperty("记录更新时间")
    private LocalDateTime updateTime;

    /**
     * 记录更新时间
     */
    @ApiModelProperty("记录更新时间")
    @ExcelAttribute(order = 15, headerName = "记录更新时间")
    private String updateTimeStr;

    @ApiModelProperty("支付类型")
    @ExcelAttribute(order = 10, headerName = "支付方式")
    private String payTypeStr;

    @ApiModelProperty("支付状态")
    @ExcelAttribute(order = 11, headerName = "支付状态")
    private String orderStatusStr;

    @ApiModelProperty("退款状态")
    @ExcelAttribute(order = 12, headerName = "退款状态")
    private String orderRefundStatusStr;


    @ApiModelProperty("支付渠道")
    private String payChannelStr;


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

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getPayTypeStr() {
        return payTypeStr;
    }

    public void setPayTypeStr(String payTypeStr) {
        this.payTypeStr = payTypeStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public String getOrderRefundStatusStr() {
        return orderRefundStatusStr;
    }

    public void setOrderRefundStatusStr(String orderRefundStatusStr) {
        this.orderRefundStatusStr = orderRefundStatusStr;
    }

    public String getPayChannelStr() {
        return payChannelStr;
    }

    public void setPayChannelStr(String payChannelStr) {
        this.payChannelStr = payChannelStr;
    }

    public String getMemberCardInfoStr() {
        return memberCardInfoStr;
    }

    public void setMemberCardInfoStr(String memberCardInfoStr) {
        this.memberCardInfoStr = memberCardInfoStr;
    }

    public Double getPayStr() {
        return payStr;
    }

    public void setPayStr(Double payStr) {
        this.payStr = payStr;
    }
}
