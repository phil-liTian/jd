package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class OrderDetailResponse {
    private  Long id;
    /**
     * 配置类型 ServiceTypeEnum
     */
    
    private Integer type;
    /**
     * 领取数量
     */
    
    private Integer num;
    /**
     * 支付金额
     */
    
    private Double payAmount;

    /**
     * 支付积分
     */
    
    private Double payBonus;
    /**
     * 领取点
     */
    
    private String address;
    /**
     * 服务详情
     */
    
    private String itemRemark;

    /**
     * 券相关信息
     */
    
    private List<OrderCouponResponse> couponInfoList;

    /**
     * 订单编号
     */
    
    private String orderNo;
    /**
     * 记录创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    
    private Integer payChannel;
    /**
     * 支付时间
     */

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime payTime;
    /**
     * 支付平台交易号
     */
    
    private String paymentPlatformTradeNo;
    /**
     * 支付状态 ServiceOrderPayStatusEnum
     */
    
    private Integer orderStatus;


    /**
     * 退款状态 ServiceOrderRefundStatusEnum
     */
    
    private Integer orderRefundStatus;
    private  String payOrderID;
    private Integer payType;

    private String itemName;

    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    private List<OrderCouponResponse> infocouponInfoList;

    public List<OrderCouponResponse> getInfocouponInfoList() {
        return infocouponInfoList;
    }

    public void setInfocouponInfoList(List<OrderCouponResponse> infocouponInfoList) {
        this.infocouponInfoList = infocouponInfoList;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public  Double getPrice() {
        switch (payType){
            case 1:
                return payAmount/num;
            case 2:
                return payBonus/num;
        }
        return 0d;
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

    public Double getPayBonus() {
        return payBonus;
    }

    public void setPayBonus(Double payBonus) {
        this.payBonus = payBonus;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getItemRemark() {
        return itemRemark;
    }

    public void setItemRemark(String itemRemark) {
        this.itemRemark = itemRemark;
    }

    public List<OrderCouponResponse> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<OrderCouponResponse> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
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


}
