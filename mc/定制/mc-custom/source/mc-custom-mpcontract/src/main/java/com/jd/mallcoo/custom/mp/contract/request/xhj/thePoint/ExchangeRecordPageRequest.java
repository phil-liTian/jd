package com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-25
 */
public class ExchangeRecordPageRequest extends BasePageRequest {

    /**
     *
     */
    @JsonProperty("OrderNo")
    private String  orderNo;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private Long userId;

    /**
     * 用户id
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime endTime;
    /**
     * 状态
     * 1：失败
     * 2：成功
     */
    @JsonProperty("Status")
    private  Integer status;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
