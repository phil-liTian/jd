package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：
 */
public class QryWYPayOrderInfoRes extends BaseDto {

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    @ExcelAttribute(order = 1, headerName = "商场ID")
    public Long mallid;

    /**
     * 支付订单下单时间
     */
    @ApiModelProperty(value = "支付订单下单时间")
    @ExcelAttribute(order = 2, headerName = "支付订单下单时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payOrderTime;

    /**
     * 缴费单号
     */
    @ApiModelProperty(value = "缴费单号")
    @ExcelAttribute(order = 3, headerName = "缴费单号")
    private String payOrderNum;

    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    private BigDecimal payTotalAmount;

    /**
     * 支付总金额
     */
    @ApiModelProperty(value = "支付总金额")
    @ExcelAttribute(order = 4, headerName = "支付总金额")
    private String payTotalAmountStr;

    /**
     * 支付状态
     */
    @ApiModelProperty(value = "支付状态")
    private Integer payStatus;

    /**
     * 支付状态字符串
     */
    @ApiModelProperty(value = "支付状态字符串")
    @ExcelAttribute(order = 5, headerName = "支付状态")
    private String payStatusStr;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @ExcelAttribute(order = 6, headerName = "支付时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payTime;

    /**
     * 支付时间
     */
    @ApiModelProperty(value = "支付时间字符串")
    private String payTimeStr;

    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    @ExcelAttribute(order = 7, headerName = "申请单编号")
    private String formId;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    @ExcelAttribute(order = 8, headerName = "车牌号")
    private String carNum;

    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;

    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    @ExcelAttribute(order = 9, headerName = "包月时长")
    private String monthlyTimeStr;

    /**
     * 包月单价
     */
    @ApiModelProperty(value = "包月单价")
    private BigDecimal monthlyPrice;

    /**
     * 包月单价
     */
    @ApiModelProperty(value = "包月单价")
    @ExcelAttribute(order = 10, headerName = "包月单价")
    private String monthlyPriceStr;

    /**
     * 推送状态
     */
    @ApiModelProperty(value = "推送状态")
    private Integer pushStatus;

    /**
     * 推送状态字符串
     */
    @ApiModelProperty(value = "推送状态字符串")
    @ExcelAttribute(order = 11, headerName = "推送状态")
    private String pushStatusStr;

    public String getPayTotalAmountStr() {
        return payTotalAmountStr;
    }

    public void setPayTotalAmountStr(String payTotalAmountStr) {
        this.payTotalAmountStr = payTotalAmountStr;
    }

    public String getMonthlyTimeStr() {
        return monthlyTimeStr;
    }

    public void setMonthlyTimeStr(String monthlyTimeStr) {
        this.monthlyTimeStr = monthlyTimeStr;
    }

    public String getMonthlyPriceStr() {
        return monthlyPriceStr;
    }

    public void setMonthlyPriceStr(String monthlyPriceStr) {
        this.monthlyPriceStr = monthlyPriceStr;
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public LocalDateTime getPayOrderTime() {
        return payOrderTime;
    }

    public void setPayOrderTime(LocalDateTime payOrderTime) {
        this.payOrderTime = payOrderTime;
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

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public String getPayStatusStr() {
        return payStatusStr;
    }

    public void setPayStatusStr(String payStatusStr) {
        this.payStatusStr = payStatusStr;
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

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public BigDecimal getMonthlyPrice() {
        return monthlyPrice;
    }

    public void setMonthlyPrice(BigDecimal monthlyPrice) {
        this.monthlyPrice = monthlyPrice;
    }

    public Integer getPushStatus() {
        return pushStatus;
    }

    public void setPushStatus(Integer pushStatus) {
        this.pushStatus = pushStatus;
    }

    public String getPushStatusStr() {
        return pushStatusStr;
    }

    public void setPushStatusStr(String pushStatusStr) {
        this.pushStatusStr = pushStatusStr;
    }
}
