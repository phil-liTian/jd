package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class GetApplyByIdResponse extends BaseDto {

    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;

    /**
     * 审核时间
     */
    @ApiModelProperty(value = "审核时间")
    private LocalDateTime examineTime;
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
     * 生效方式
     */
    @ApiModelProperty(value = "生效方式")
    private Integer effectiveMode;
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
     * 车场Id
     */
    @ApiModelProperty(value = "车场Id")
    private String parkId;
    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;
    @ApiModelProperty(value = "申请单状态")
    private Integer formStatus;

    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因")
    private String rejectReason;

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
    /**
     * 支付单信息
     */
    @ApiModelProperty(value = "支付单信息")
    private  WYPayOrderInfoResponse payOrderInfo;


    /**
     * 是否已支付
     */
    @ApiModelProperty(value = "是否已支付")
    private Boolean isPay;

    public Boolean getPay() {
        return isPay;
    }

    public void setPay(Boolean pay) {
        isPay = pay;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
    }

    public LocalDateTime getExamineTime() {
        return examineTime;
    }

    public void setExamineTime(LocalDateTime examineTime) {
        this.examineTime = examineTime;
    }

    public Integer getEffectiveMode() {
        return effectiveMode;
    }

    public void setEffectiveMode(Integer effectiveMode) {
        this.effectiveMode = effectiveMode;
    }

    public String getParkId() {
        return parkId;
    }

    public void setParkId(String parkId) {
        this.parkId = parkId;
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

    public Integer getFormStatus() {
        return formStatus;
    }

    public void setFormStatus(Integer formStatus) {
        this.formStatus = formStatus;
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

    public WYPayOrderInfoResponse getPayOrderInfo() {
        return payOrderInfo;
    }

    public void setPayOrderInfo(WYPayOrderInfoResponse payOrderInfo) {
        this.payOrderInfo = payOrderInfo;
    }
}
