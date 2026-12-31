package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class ServiceReceiveOrderorderListResponse {

    /**
     * 主键
     */
    private long id;

    /**
     * 订单编号
     */
    private String orderNo;
    /**
     * 领取数量
     */
    private Integer num;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 配置类型 ServiceTypeEnum
     */
    private Integer type;

    /**
     * 支付金额
     */
    private Double payAmount;

    /**
     * 支付积分
     */
    private Double payBonus;

    /**
     * 支付类型 ServicePayTypeEnum- 1:钱、2:积分
     */
    private Integer payType;


    /**
     * 支付状态 ServiceOrderPayStatusEnum
     */
    private Integer orderStatus;


    /**
     * 退款状态 ServiceOrderRefundStatusEnum
     */
    private Integer orderRefundStatus;

    /**
     * 单价
     * @return
     */
    public Double getPricr() {
        switch (payType) {
            case 1:
                return payAmount / num;
            case 2:
                return payBonus / num;
        }
        return 0d;
    }

    private String itemName;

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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public  LocalDateTime getExpireTime(){
        return createTime.plusMinutes(15);
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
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
