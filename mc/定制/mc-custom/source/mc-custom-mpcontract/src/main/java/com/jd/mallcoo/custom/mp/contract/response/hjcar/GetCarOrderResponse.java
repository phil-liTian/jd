package com.jd.mallcoo.custom.mp.contract.response.hjcar;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.PayTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.CarOrderStatusEnum;
import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.enums.PermissionType;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 荟聚 月租车订单
 */
public class GetCarOrderResponse extends BaseDto {
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    @ExcelProperty("订单编号")
    private String orderNo;

    /**
     * 套餐名称
     */
    @ApiModelProperty(value = "套餐名称")
    @ExcelProperty("套餐名称")
    private String title;

    /**
     * UID
     */
    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userID;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    @Desensitized(type = PermissionType.Mobile)
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "PlateNo")
    @ExcelProperty("车牌号")
    private String plateNo;

    /**
     * 单次购买时长（天）
     */
    @ApiModelProperty(value = "购买时长（天）")
    @ExcelProperty("购买时长（天）")
    private Integer day;


    /**
     * 套餐金额
     */
    @ApiModelProperty(value = "套餐金额")
    @ExcelProperty("套餐金额")
    private String orderAmount;


    /**
     * 生效日期
     */
    @ApiModelProperty(value = "生效日期")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;
    @ExcelProperty("生效日期")
    private String startDateStr;
    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;
    @ExcelProperty("失效日期")
    private String endDateStr;


    /**
     * 创建支付单时间
     */
    @ApiModelProperty(value = "创建支付单时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createPaymentTime;

    /**
     *  支付金额
     */
    @ApiModelProperty(value = "支付金额")
    @ExcelProperty("支付金额")
    private BigDecimal payAmount;

    /**
     *  支付方式 支付渠道 PayTypeEnum
     */
    @ApiModelProperty(value = "支付方式")
    @ExcelIgnore
    private Integer payChannel;

    @ExcelProperty("支付方式")
    private String payChannelStr;

    /**
     *  支付时间
     */
    @ApiModelProperty(value = "支付时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payTime;
    @ExcelProperty("支付时间")
    private String payTimeStr;

    /**
     * 支付状态 PayStatus
     */
    @ApiModelProperty(value = "支付状态")
    @ExcelIgnore
    private Integer payStatus;
    @ExcelProperty("支付状态")
    private String payStatusStr;

    /**
     * 订单状态 CarOrderStatusEnum
     */
    @ApiModelProperty(value = "订单状态")
    @ExcelIgnore
    private Integer orderStatus;
    @ExcelProperty("订单状态")
    private String orderStatusStr;


    /**
     * 申请发票编号
     */
    @ApiModelProperty(value = "申请发票编号")
    @ExcelProperty("申请发票编号")
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    @ApiModelProperty(value = "开票状态")
    @ExcelIgnore
    private Integer invoiceStatus;

    @ExcelProperty("开票状态")
    private String invoiceStatusStr;

    public String getInvoiceStatusStr() {
        return invoiceStatusStr;
    }

    public void setInvoiceStatusStr(String invoiceStatusStr) {
        this.invoiceStatusStr = invoiceStatusStr;
    }

    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        if(invoiceStatus != null){
            String invoiceStatusStr = "";
            if(invoiceStatus != null){
                switch(invoiceStatus){
                    case -4:
                        invoiceStatusStr = "申请失败";
                        break;
                    case -3:
                        invoiceStatusStr = "开票失败";
                        break;
                    case -1:
                        invoiceStatusStr = "预下单超时";
                        break;
                    case 1:
                        invoiceStatusStr = "预下单成功";
                        break;
                    case 2:
                        invoiceStatusStr = "开票中";
                        break;
                    case 3:
                        invoiceStatusStr = "开票成功";
                        break;
                }
            }
            this.invoiceStatusStr = invoiceStatusStr;
        }
        this.invoiceStatus = invoiceStatus;
    }

    public String getPayStatusStr() {
        return payStatusStr;
    }

    public void setPayStatusStr(String payStatusStr) {
        this.payStatusStr = payStatusStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public String getPayChannelStr() {
        return payChannelStr;
    }

    public void setPayChannelStr(String payChannelStr) {
        this.payChannelStr = payChannelStr;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getStartDateStr() {
        return startDateStr;
    }

    public void setStartDateStr(String startDateStr) {
        this.startDateStr = startDateStr;
    }

    public String getEndDateStr() {
        return endDateStr;
    }

    public void setEndDateStr(String endDateStr) {
        this.endDateStr = endDateStr;
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
    }

    public String getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(String orderAmount) {
        this.orderAmount = orderAmount;
    }

    public LocalDateTime getStartDate() {
        return startDate;
    }

    public void setStartDate(LocalDateTime startDate) {
        this.startDate = startDate;
        if(startDate != null){
            this.startDateStr = startDate.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public LocalDateTime getEndDate() {
        return endDate;
    }

    public void setEndDate(LocalDateTime endDate) {
        this.endDate = endDate;
        if(endDate != null){
            this.endDateStr = endDate.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public LocalDateTime getCreatePaymentTime() {
        return createPaymentTime;
    }

    public void setCreatePaymentTime(LocalDateTime createPaymentTime) {
        this.createPaymentTime = createPaymentTime;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
        if(payChannel != null){
            this.payChannelStr = PayTypeEnum.getDesc(payChannel);
        }
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
        if(payTime != null){
            this.payTimeStr = payTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
        if(payStatus != null){
            this.payStatusStr = PayStatusEnum.getDesc(payStatus);
        }
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {

        if(orderStatus != null){
            this.orderStatusStr = CarOrderStatusEnum.getDesc(orderStatus);
        }
        this.orderStatus = orderStatus;
    }
}
