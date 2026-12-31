package com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Document(collection = "HJLeaseOrder")
public class HJLeaseOrder extends BaseIDEntity {
    /**
     * 客户端唯一ID
     */
    @Field(value = "UUID")
    private String uuid;

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 外部订单编号
     */
    @Field(value = "RefOrderNo")
    private String refOrderNo;

    /**
     * 使用费支付单号
     */
    @Field(value = "UFOrderNo")
    private String ufOrderNo;


    /**
     * 物品名称
     */
    @Field(value = "ItemTitle")
    private String itemTitle;

    /**
     * 配置类型 HJ - LeaseDeviceTypeEnum
     */
    @Field(value = "DeviceType")
    private Integer deviceType;
    //1: 大柜 2中柜 3小柜
    @Field(value = "SubDeviceType")
    private Integer subDeviceType;

    /**
     * 租借方式
     * 0: 无需归还
     * 1: 需要归还
     */
    @Field(value = "ReturnType")
    private Integer returnType;

    /**
     * 服务费方式
     * 0: 按次收费
     * 1: 按时长收费
     * 2: 分柜按时计费
     */
    @Field(value = "ServiceType")
    private Integer serviceType;

    /**
     * 服务费配置
     */
    @Field(value = "ServiceChargeList")
    private List<ServiceChargeConfig> serviceChargeList;

    /**
     * 设备编号
     */
    @Field(value = "DeviceNo")
    private String deviceNo;

    /**
     * 设备子编号
     */
    @Field(value = "SubDeviceNo")
    private String subDeviceNo;

    /**
     * 柜子编号
     */
    @Field(value = "CabinetNo")
    private String cabinetNo;

    /**
     * 打开状态
     */
    @Field(value = "OpenStatus")
    private String openStatus;

    /**
     * 创建时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;//DateTime 是 创建时间，格式 yyyyMMdd HH:mm:ss
    /**
     * 归还时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;// DateTime 否 归还时间，格式 yyyyMMdd HH:mm:ss
    /**
     * 使用时长,分钟为单位
     */
    @Field(value = "UseMinutes")
    private Long useMinutes;//Int 否   使用时长，分钟为单位，如果未归还，则 为空

    /**
     * 租借地址
     */
    @Field(value = "LeaseAddress")
    private String leaseAddress;

    /**
     * 归还地址
     */
    @Field(value = "RemandAddress")
    private String remandAddress;

    /**
     * UID
     */
    @Field(value = "UserID")
    private Long userID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员卡 主键
     */
    @Field(value = "CardTypeID")
    private Integer cardTypeID;

    /**
     * 会员卡名称
     */
    @Field(value = "CardTitle")
    private String cardTitle;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;

    /**
     * 当前卡级可 优惠时长/抵扣时长 （按时收费）
     */
    @Field(value = "DiscountDuration")
    private Integer discountDuration;


    /**
     * 当前卡级可 抵扣金额 （按次收费）
     */
    @Field(value = "DiscountAmount")
    private BigDecimal discountAmount;

    /**
     * 当前订单是否使用会员抵扣
     */
    @Field(value = "HasMemberDiscount")
    private boolean hasMemberDiscount;

    /**
     * 押金 支付单ID
     */
    @Field(value = "PayOrderID")
    private String payOrderID;

    /**
     * 押金 支付平台交易号
     */
    @Field(value = "PaymentPlatformTradeNo")
    private String paymentPlatformTradeNo;

    /**
     * 押金 退款ID
     */
    @Field(value = "RefundOrderID")
    private String refundOrderID;

    /**
     * 押金 支付金额
     */
    @Field(value = "PayAmount")
    private BigDecimal payAmount;

    /**
     * 押金 支付方式 支付渠道 PayTypeEnum
     */
    @Field(value = "PayChannel")
    private Integer payChannel;

    /**
     * 押金 支付时间
     */
    @Field(value = "PayTime")
    private LocalDateTime payTime;

    /**
     * 订单状态 LeaseOrderStatus
     */
    @Field(value = "OrderStatus")
    private Integer orderStatus;

    /**
     * 使用费 支付单ID
     */
    @Field(value = "UFPayOrderID")
    private String ufPayOrderID;

    /**
     * 使用费 支付平台交易号
     */
    @Field(value = "UFPaymentPlatformTradeNo")
    private String ufPaymentPlatformTradeNo;

    /**
     * 使用费 退款ID
     */
    @Field(value = "UFRefundOrderID")
    private String ufRefundOrderID;


    /**
     * 订单 使用费总金额
     */
    @Field(value = "UFOrderAmount")
    private BigDecimal ufOrderAmount;

    /**
     * 订单 实际支付使用费金额
     */
    @Field(value = "UFPayAmount")
    private BigDecimal ufPayAmount;

    /**
     * 使用费 支付方式 支付渠道 PayTypeEnum
     */
    @Field(value = "UFPayChannel")
    private Integer ufPayChannel;

    /**
     * 使用费 支付时间
     */
    @Field(value = "UFPayTime")
    private LocalDateTime ufPayTime;

    /**
     * 抵扣 使用积分值
     */
    @Field(value = "UFPayBonus")
    private Double ufPayBonus;

    /**
     * 积分抵扣金额值
     */
    @Field(value = "BonusDeductionAmount")
    private BigDecimal bonusDeductionAmount;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @Field(value = "BonusStatus")
    private int bonusStatus;

    /**
     * 扣减积分 RefID
     */
    @Field(value = "BonusRefID")
    private String bonusRefID;

    /**
     * 退款到账时间
     */
    @Field(value = "RefundTime")
    private LocalDateTime refundTime;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;

    @Field(value = "Remarks")
    private String remarks;

    /**
     * 创建支付单时间
     */
    @Field(value = "CreatePaymentTime")
    private LocalDateTime createPaymentTime;


    public String getCabinetNo() {
        return cabinetNo;
    }

    public void setCabinetNo(String cabinetNo) {
        this.cabinetNo = cabinetNo;
    }

    public LocalDateTime getCreatePaymentTime() {
        return createPaymentTime;
    }

    public void setCreatePaymentTime(LocalDateTime createPaymentTime) {
        this.createPaymentTime = createPaymentTime;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
    }

    public List<ServiceChargeConfig> getServiceChargeList() {
        return serviceChargeList;
    }

    public void setServiceChargeList(List<ServiceChargeConfig> serviceChargeList) {
        this.serviceChargeList = serviceChargeList;
    }

    public Integer getSubDeviceType() {
        return subDeviceType;
    }

    public void setSubDeviceType(Integer subDeviceType) {
        this.subDeviceType = subDeviceType;
    }

    public String getSubDeviceNo() {
        return subDeviceNo;
    }

    public void setSubDeviceNo(String subDeviceNo) {
        this.subDeviceNo = subDeviceNo;
    }

    public String getBonusRefID() {
        return bonusRefID;
    }

    public void setBonusRefID(String bonusRefID) {
        this.bonusRefID = bonusRefID;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public Integer getReturnType() {
        return returnType;
    }

    public void setReturnType(Integer returnType) {
        this.returnType = returnType;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public String getUfOrderNo() {
        return ufOrderNo;
    }

    public void setUfOrderNo(String ufOrderNo) {
        this.ufOrderNo = ufOrderNo;
    }

    public String getItemTitle() {
        return itemTitle;
    }

    public void setItemTitle(String itemTitle) {
        this.itemTitle = itemTitle;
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
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Long getUseMinutes() {
        return useMinutes;
    }

    public void setUseMinutes(Long useMinutes) {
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

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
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
        return discountDuration;
    }

    public void setDiscountDuration(Integer discountDuration) {
        this.discountDuration = discountDuration;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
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
    }

    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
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

    public BigDecimal getUfPayAmount() {
        return ufPayAmount;
    }

    public void setUfPayAmount(BigDecimal ufPayAmount) {
        this.ufPayAmount = ufPayAmount;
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
    }

    public Double getUfPayBonus() {
        return ufPayBonus;
    }

    public void setUfPayBonus(Double ufPayBonus) {
        this.ufPayBonus = ufPayBonus;
    }

    public BigDecimal getUfOrderAmount() {
        return ufOrderAmount;
    }

    public void setUfOrderAmount(BigDecimal ufOrderAmount) {
        this.ufOrderAmount = ufOrderAmount;
    }

    public BigDecimal getBonusDeductionAmount() {
        return bonusDeductionAmount;
    }

    public void setBonusDeductionAmount(BigDecimal bonusDeductionAmount) {
        this.bonusDeductionAmount = bonusDeductionAmount;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = new ArrayList<>(); // 拆分log ,单独表记录
    }

    public int getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(int bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getLeaseAddress() {
        return leaseAddress;
    }

    public void setLeaseAddress(String leaseAddress) {
        this.leaseAddress = leaseAddress;
    }

    public String getRemandAddress() {
        return remandAddress;
    }

    public void setRemandAddress(String remandAddress) {
        this.remandAddress = remandAddress;
    }
}
