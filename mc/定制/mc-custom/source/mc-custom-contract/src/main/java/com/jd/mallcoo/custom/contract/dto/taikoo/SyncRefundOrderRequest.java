package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:09
 * @Desc TODO
 */
public class SyncRefundOrderRequest extends BaseMallIDRequest {

    /**
     * 礼品id
     */
    private long id;

    /**
     * 来源业务单号(唯一性)
     */
    private String businessId;

    /**
     * 退单编号
     */
    private String refundOrderNo;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 兑换时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime refundTime;

    /**
     * 兑换积分
     */
    private int refundPoint;

    /**
     * 兑换状态
     */
    private int exchangeStatus;

    /**
     * 说明
     */
    private String remark;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public int getRefundPoint() {
        return refundPoint;
    }

    public void setRefundPoint(int refundPoint) {
        this.refundPoint = refundPoint;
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
}
