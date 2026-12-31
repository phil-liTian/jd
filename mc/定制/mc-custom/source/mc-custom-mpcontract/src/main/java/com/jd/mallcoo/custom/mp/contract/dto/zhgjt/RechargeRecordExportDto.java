package com.jd.mallcoo.custom.mp.contract.dto.zhgjt;

import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.write.style.ColumnWidth;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalDateTimeConverter;

import java.time.LocalDateTime;

/**
 * 充值记录导出DTO
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
public class RechargeRecordExportDto {
    /**
     * 充值订单号
     */
    @ExcelProperty("充值订单号")
    @ColumnWidth(20)
    @JsonProperty("RechargeOrderNo")
    private String rechargeOrderNo;
    
    /**
     * 充值日期
     */
    @ExcelProperty(value = "充值日期", converter = LocalDateTimeConverter.class)
    @ColumnWidth(15)
    @JsonProperty("RechargeDate")
    private LocalDateTime rechargeDate;
    
    /**
     * 充值金额
     */
    @ExcelProperty("充值金额")
    @ColumnWidth(15)
    @JsonProperty("RechargeAmount")
    private String rechargeAmount;
    
    /**
     * 到账金额
     */
    @ExcelProperty("到账金额")
    @ColumnWidth(15)
    @JsonProperty("ActualAmount")
    private String actualAmount;
    
    /**
     * 充值用户名称
     */
    @ExcelProperty("充值用户名称")
    @ColumnWidth(15)
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 充值用户手机号
     */
    @ExcelProperty("充值用户手机号")
    @ColumnWidth(15)
    @JsonProperty("UserMobile")
    private String userMobile;

    /**
     * 用户ID
     */
    @ExcelProperty("用户ID")
    private Long userId;

    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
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