package com.jd.mallcoo.custom.contract.request.zhgjt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * 新增充值记录请求
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
public class AddRechargeRecordRequest extends BaseMallIDRequest {
    /**
     * 充值订单号
     */
    @JsonProperty("RechargeOrderNo")
    private String rechargeOrderNo;
    
    /**
     * 充值日期
     */
    @JsonProperty("RechargeDate")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime rechargeDate;
    
    /**
     * 充值金额
     */
    @JsonProperty("RechargeAmount")
    private String rechargeAmount;
    
    /**
     * 到账金额
     */
    @JsonProperty("ActualAmount")
    private String actualAmount;
    
    /**
     * 充值用户名称
     */
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 充值用户手机号
     */
    @JsonProperty("UserMobile")
    private String userMobile;

    public String getRechargeOrderNo() {
        return rechargeOrderNo;
    }

    public void setRechargeOrderNo(String rechargeOrderNo) {
        this.rechargeOrderNo = rechargeOrderNo;
    }

    public LocalDateTime getRechargeDate() {
        return rechargeDate;
    }

    public void setRechargeDate(LocalDateTime rechargeDate) {
        this.rechargeDate = rechargeDate;
    }

    public String getRechargeAmount() {
        return rechargeAmount;
    }

    public void setRechargeAmount(String rechargeAmount) {
        this.rechargeAmount = rechargeAmount;
    }

    public String getActualAmount() {
        return actualAmount;
    }

    public void setActualAmount(String actualAmount) {
        this.actualAmount = actualAmount;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }
}