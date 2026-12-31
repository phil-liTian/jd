package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class GetApplyRecordResponse extends BaseDto {


    private String remark;
    /**
     * 审核状态
     */
    @ApiModelProperty(value = "审核状态")
    private Integer examineStatus;

    @ApiModelProperty(value = "申请单状态")
    private Integer formStatus;
    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    private String carNum;
    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;
    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;
    /**
     * 申请类型
     */
    @ApiModelProperty(value = "申请类型")
    private Integer formType;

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
     * 审核时间
     */
    @ApiModelProperty(value = "审核时间")
    private LocalDateTime examineTime;
    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因")
    private  String rejectReason;

    /**
     * 是否已支付
     */
    @ApiModelProperty(value = "是否已支付")
    private Boolean isPay;

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Integer getFormStatus() {
        return formStatus;
    }

    public void setFormStatus(Integer formStatus) {
        this.formStatus = formStatus;
    }

    public Integer getFormType() {
        return formType;
    }

    public void setFormType(Integer formType) {
        this.formType = formType;
    }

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

    public Integer getExamineStatus() {
        return examineStatus;
    }

    public void setExamineStatus(Integer examineStatus) {
        this.examineStatus = examineStatus;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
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

    public LocalDateTime getExamineTime() {
        return examineTime;
    }

    public void setExamineTime(LocalDateTime examineTime) {
        this.examineTime = examineTime;
    }
}
