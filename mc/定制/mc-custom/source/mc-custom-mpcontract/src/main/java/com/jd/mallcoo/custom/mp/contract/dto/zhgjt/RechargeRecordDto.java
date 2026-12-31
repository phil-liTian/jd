package com.jd.mallcoo.custom.mp.contract.dto.zhgjt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.time.LocalDateTime;

/**
 * 充值记录DTO
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
public class RechargeRecordDto {
    /**
     * 记录ID
     */
    @JsonProperty("Id")
    private Long id;
    
    /**
     * 充值订单号
     */
    @JsonProperty("RechargeOrderNo")
    private String rechargeOrderNo;
    
    /**
     * 充值日期
     */
    @JsonProperty("RechargeDate")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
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
    
    /**
     * 状态
     */
    @JsonProperty("Status")
    private String status;
    
    /**
     * 说明
     */
    @JsonProperty("Remarks")
    private String remarks;
    
    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private Long userId;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}