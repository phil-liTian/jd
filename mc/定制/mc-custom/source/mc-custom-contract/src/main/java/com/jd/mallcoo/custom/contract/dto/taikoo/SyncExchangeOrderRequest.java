package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:09
 * @Desc TODO
 */
public class SyncExchangeOrderRequest extends BaseMallIDRequest {

    /**
     * 礼品id
     */
    private long id;

    /**
     * 兑换数量
     */
    private int count;

    /**
     * 来源业务单号(唯一性)
     */
    private String businessId;

    /**
     * 订单编号
     */
    private String orderNo;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 所属商场code
     */
    private String mallCode;

    /**
     * 所属商场名称
     */
    private String mallName;

    /**
     * 兑换时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime exchangeTime;

    /**
     * 兑换方式
     */
    private int payType = 1;

    /**
     * 兑换积分
     */
    private int payPoint;

    /**
     * 兑换状态
     */
    private int exchangeStatus;

    /**
     * 说明
     */
    private String remark;

    /**
     * 卡级别
     */
    private TglCardLevelModel cardType;

    /**
     * 收货地址
     */
    private String postageAddress;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public int getPayType() {
        return payType;
    }

    public void setPayType(int payType) {
        this.payType = payType;
    }

    public int getPayPoint() {
        return payPoint;
    }

    public void setPayPoint(int payPoint) {
        this.payPoint = payPoint;
    }

    public int getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(int exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public TglCardLevelModel getCardType() {
        return cardType;
    }

    public void setCardType(TglCardLevelModel cardType) {
        this.cardType = cardType;
    }

    public String getPostageAddress() {
        return postageAddress;
    }

    public void setPostageAddress(String postageAddress) {
        this.postageAddress = postageAddress;
    }
}
