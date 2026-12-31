package com.jd.mallcoo.custom.mp.contract.response.hjlease;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseDeviceTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseOrderStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.enums.PermissionType;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetLeaseOrderResponse extends BaseDto {

    /**
     * 订单编号
     */
    @ExcelProperty("订单编号")
    private String orderNo;

    /**
     * 外部订单编号
     */
    @ExcelProperty("外部订单编号")
    private String refOrderNo;

    /**
     * 物品名称
     */
    @ExcelProperty("物品名称")
    private String itemTitle;

    /**
     * 配置类型 HJ - LeaseDeviceTypeEnum
     */
    @ExcelIgnore
    private Integer deviceType;

    @ExcelProperty
    private String deviceTypeStr;

    /**
     * 设备编号
     */
    @ExcelProperty("设备编号")
    private String deviceNo;

    /**
     * 设备子编号
     */
    @ExcelProperty(value = "设备子编号")
    private String subDeviceNo;

    /**
     * 柜子编号
     */
    @ExcelProperty(value = "柜子编号")
    private String cabinetNo;

    /**
     * 打开状态
     */
    private String openStatus;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime startTime;//DateTime 是 创建时间，格式 yyyyMMdd HH:mm:ss

    @ExcelProperty("租借时间")
    private String startTimeStr;


    /**
     * 归还时间
     */
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;// DateTime 否 归还时间，格式 yyyyMMdd HH:mm:ss

    @ExcelProperty("归还时间")
    private String endTimeStr;

    /**
     * 使用时长,分钟为单位
     */
    @ExcelProperty("使用时长")
    private Integer useMinutes;//Int 否   使用时长，分钟为单位，如果未归还，则 为空

    /**
     * UID
     */
    @ExcelProperty("UID")
    private Long userID;

    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    @Desensitized(type = PermissionType.Mobile)
    private String mobile;

    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 会员卡 主键
     */
    @ExcelIgnore
    private Long cardTypeID;

    /**
     * 会员卡名称
     */
    @ExcelProperty("会员卡名称")
    private String cardTitle;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @ExcelIgnore
    private Integer cardLevel;

    /**
     * 当前卡级可 优惠时长/抵扣时长
     */
    @ExcelProperty("卡级抵扣时长")
    private Integer DiscountDuration;

    /**
     * 支付单ID
     */
    @ExcelProperty("押金支付单ID")
    private String payOrderID;

    /**
     * 支付平台交易号
     */
    @ExcelIgnore
    private String paymentPlatformTradeNo;

    /**
     * 退款ID
     */
    @ExcelIgnore
    private String refundOrderID;

    /**
     * 支付押金金额
     */
    @ExcelProperty("押金金额")
    private BigDecimal payAmount;

    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    @ExcelIgnore
    private Integer payChannel;

    /**
     * 支付时间
     */
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime payTime;

    @ExcelProperty("押金支付时间")
    private String payTimeStr;

    /**
     * 订单状态 LeaseOrderStatus
     */
    @ExcelIgnore
    private Integer orderStatus;
    @ExcelProperty("订单状态")
    private String orderStatusStr;

    /**
     * 使用费 支付单ID
     */
    @ExcelProperty("使用费支付单ID")
    private String ufPayOrderID;

    /**
     * 支付平台交易号
     */
    @ExcelIgnore
    private String ufPaymentPlatformTradeNo;

    /**
     * 退款ID
     */
    @ExcelIgnore
    private String ufRefundOrderID;

    /**
     * 订单 使用费总金额
     */
    @ExcelProperty(value = "应付金额")
    private BigDecimal ufOrderAmount;

    /**
     * 当前订单是否使用会员抵扣
     */
    @ExcelIgnore
    private boolean hasMemberDiscount;

    /**
     * 当前卡级可 优惠时长/抵扣时长 （按时收费）
     */
    @ExcelProperty(value = "权益抵扣时长")
    private Integer discountDuration;

    /**
     * 当前卡级可 抵扣金额 （按次收费）
     */
    @ExcelProperty(value = "权益抵扣费用")
    private BigDecimal discountAmount;


    /**
     * 使用费支付金额
     */
    @ExcelProperty("使用费金额")
    private BigDecimal ufPayAmount;

    /**
     * 支付方式 支付渠道 PayTypeEnum
     */
    @ExcelIgnore
    private Integer ufPayChannel;

    /**
     * 支付时间
     */
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime ufPayTime;
    @ExcelProperty("使用费支付时间")
    private String ufPayTimeStr;

    /**
     * 使用积分值
     */
    @ExcelProperty("使用积分")
    private Double ufPayBonus;

    /**
     * 积分抵扣金额值
     */
    @ExcelProperty(value = "积分抵扣金额值")
    private BigDecimal bonusDeductionAmount;


    @ExcelProperty(value = "总优惠金额")
    private BigDecimal totalDeductionAmount;

    /**
     * 积分抵扣配置
     */
    @ExcelIgnore
    private PointDeductionModel pointDeductionConfig;

    /**
     * 日志
     */
    @ExcelIgnore
    private List<OperateLogDto> logs;

    @ExcelProperty("备注")
    private String remarks;

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
    }

    public String getPayTimeStr() {
        return payTimeStr;
    }

    public void setPayTimeStr(String payTimeStr) {
        this.payTimeStr = payTimeStr;
    }

    public String getUfPayTimeStr() {
        return ufPayTimeStr;
    }

    public void setUfPayTimeStr(String ufPayTimeStr) {
        this.ufPayTimeStr = ufPayTimeStr;
    }

    public String getSubDeviceNo() {
        return subDeviceNo;
    }

    public void setSubDeviceNo(String subDeviceNo) {
        this.subDeviceNo = subDeviceNo;
    }

    public String getCabinetNo() {
        return cabinetNo;
    }

    public void setCabinetNo(String cabinetNo) {
        this.cabinetNo = cabinetNo;
    }

    public String getDeviceTypeStr() {
        return deviceTypeStr;
    }

    public void setDeviceTypeStr(String deviceTypeStr) {
        this.deviceTypeStr = deviceTypeStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public void setOrderStatusStr(String orderStatusStr) {
        this.orderStatusStr = orderStatusStr;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRefOrderNo() {
        return refOrderNo;
    }

    public void setRefOrderNo(String refOrderNo) {
        this.refOrderNo = refOrderNo;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        if(deviceType != null){
            this.deviceTypeStr = CommonEnum.getEnum(deviceType, LeaseDeviceTypeEnum.class).getDesc();
        }
        this.deviceType = deviceType;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getOpenStatus() {
        return openStatus;
    }

    public void setOpenStatus(String openStatus) {
        this.openStatus = openStatus;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
        if(startTime!=null){
            this.startTimeStr = DateTimeUtil.getLocalDateTimeToStr(startTime,null);
        }
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
        if(endTime!=null){
            this.endTimeStr = DateTimeUtil.getLocalDateTimeToStr(endTime,null);
        }
    }

    public Integer getUseMinutes() {
        return useMinutes;
    }

    public void setUseMinutes(Integer useMinutes) {
        this.useMinutes = useMinutes;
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

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getDiscountDuration() {
        return DiscountDuration;
    }

    public void setDiscountDuration(Integer discountDuration) {
        DiscountDuration = discountDuration;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public String getPaymentPlatformTradeNo() {
        return paymentPlatformTradeNo;
    }

    public void setPaymentPlatformTradeNo(String paymentPlatformTradeNo) {
        this.paymentPlatformTradeNo = paymentPlatformTradeNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public Integer getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(Integer payChannel) {
        this.payChannel = payChannel;
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
        if(payTime!=null){
            this.payTimeStr = DateTimeUtil.getLocalDateTimeToStr(payTime,null);
        }
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        if(orderStatus != null){
            this.orderStatusStr = LeaseOrderStatusEnum.getDesc(orderStatus);
        }
        this.orderStatus = orderStatus;
    }

    public String getUfPayOrderID() {
        return ufPayOrderID;
    }

    public void setUfPayOrderID(String ufPayOrderID) {
        this.ufPayOrderID = ufPayOrderID;
    }

    public String getUfPaymentPlatformTradeNo() {
        return ufPaymentPlatformTradeNo;
    }

    public void setUfPaymentPlatformTradeNo(String ufPaymentPlatformTradeNo) {
        this.ufPaymentPlatformTradeNo = ufPaymentPlatformTradeNo;
    }

    public String getUfRefundOrderID() {
        return ufRefundOrderID;
    }

    public void setUfRefundOrderID(String ufRefundOrderID) {
        this.ufRefundOrderID = ufRefundOrderID;
    }

    public Integer getUfPayChannel() {
        return ufPayChannel;
    }

    public void setUfPayChannel(Integer ufPayChannel) {
        this.ufPayChannel = ufPayChannel;
    }

    public LocalDateTime getUfPayTime() {
        return ufPayTime;
    }

    public void setUfPayTime(LocalDateTime ufPayTime) {
        this.ufPayTime = ufPayTime;
        if(ufPayTime!=null){
            this.ufPayTimeStr = DateTimeUtil.getLocalDateTimeToStr(ufPayTime,null);
        }
    }

    public Double getUfPayBonus() {
        return ufPayBonus;
    }

    public void setUfPayBonus(Double ufPayBonus) {
        this.ufPayBonus = ufPayBonus;
    }

    public PointDeductionModel getPointDeductionConfig() {
        return pointDeductionConfig;
    }

    public void setPointDeductionConfig(PointDeductionModel pointDeductionConfig) {
        this.pointDeductionConfig = pointDeductionConfig;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
    }

    public BigDecimal getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(BigDecimal payAmount) {
        this.payAmount = payAmount;
    }

    public BigDecimal getUfPayAmount() {
        return ufPayAmount;
    }

    public void setUfPayAmount(BigDecimal ufPayAmount) {
        this.ufPayAmount = ufPayAmount;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public BigDecimal getUfOrderAmount() {
        return ufOrderAmount;
    }

    public void setUfOrderAmount(BigDecimal ufOrderAmount) {
        this.ufOrderAmount = ufOrderAmount;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public BigDecimal getBonusDeductionAmount() {
        return bonusDeductionAmount;
    }

    public void setBonusDeductionAmount(BigDecimal bonusDeductionAmount) {
        this.bonusDeductionAmount = bonusDeductionAmount;
    }

    public BigDecimal getTotalDeductionAmount() {
        return totalDeductionAmount;
    }

    public void setTotalDeductionAmount(BigDecimal totalDeductionAmount) {
        this.totalDeductionAmount = totalDeductionAmount;
    }

    public static class PointDeductionModel {
        /**
         * 积分值
         */
        private Integer bonus;

        /**
         * 金额值
         */
        private BigDecimal amount;

        public Integer getBonus() {
            return bonus;
        }

        public void setBonus(Integer bonus) {
            this.bonus = bonus;
        }

        public BigDecimal getAmount() {
            return amount;
        }

        public void setAmount(BigDecimal amount) {
            this.amount = amount;
        }
    }

}
