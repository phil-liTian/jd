package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class PayOrderDetailResponse {
    /**
     * 缴费单号
     */
    @ApiModelProperty(value = "缴费单号")
    private String payOrderNum;
    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    private BigDecimal payTotalAmount;

    /**
     * 支付状态
     */
    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;
    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    private LocalDateTime payTime;
    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;
    /**
     * 申请单类型
     */
    @ApiModelProperty(value = "申请单类型")
    private Integer formType;
    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;
    /**
     * 有效日期
     */
    @ApiModelProperty(value = "有效日期")
    private LocalDateTime effectiveDate;
    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    private LocalDateTime invalidDate;
    /**
     * 车场名称
     */
    @ApiModelProperty(value = "车场名称")
    private String parkName;
    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;
    /**
     * 车主信息
     */
    @ApiModelProperty(value = "车主信息")
    private WYCarOwnerInfoResponse carOwnerInfo;
    /**
     * 用户组
     */
    @ApiModelProperty(value = "用户组")
    private String userGroup;

    /**
     * 包月规则
     */
    @ApiModelProperty(value = "包月规则")
    private String monthlyRule;
    /**
     * 包月总价
     */
    @ApiModelProperty(value = "包月总价")
    private BigDecimal totalMonthlyPrice;

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public String getPayOrderNum() {
        return payOrderNum;
    }

    public void setPayOrderNum(String payOrderNum) {
        this.payOrderNum = payOrderNum;
    }

    public BigDecimal getPayTotalAmount() {
        return payTotalAmount;
    }

    public void setPayTotalAmount(BigDecimal payTotalAmount) {
        this.payTotalAmount = payTotalAmount;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public Integer getFormType() {
        return formType;
    }

    public void setFormType(Integer formType) {
        this.formType = formType;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public LocalDateTime getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(LocalDateTime effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(LocalDateTime invalidDate) {
        this.invalidDate = invalidDate;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public WYCarOwnerInfoResponse getCarOwnerInfo() {
        return carOwnerInfo;
    }

    public void setCarOwnerInfo(WYCarOwnerInfoResponse carOwnerInfo) {
        this.carOwnerInfo = carOwnerInfo;
    }

    public String getUserGroup() {
        return userGroup;
    }

    public void setUserGroup(String userGroup) {
        this.userGroup = userGroup;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public BigDecimal getTotalMonthlyPrice() {
        return totalMonthlyPrice;
    }

    public void setTotalMonthlyPrice(BigDecimal totalMonthlyPrice) {
        this.totalMonthlyPrice = totalMonthlyPrice;
    }
}
