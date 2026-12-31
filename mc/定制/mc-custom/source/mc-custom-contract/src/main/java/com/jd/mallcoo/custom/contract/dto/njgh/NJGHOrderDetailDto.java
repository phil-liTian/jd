package com.jd.mallcoo.custom.contract.dto.njgh;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 预约订单详情 DTO（C端）
 *
 * @author liuxiaoqing45
 */
public class NJGHOrderDetailDto {

    /** 订单ID */
    private Long id;
    /** 订单号 */
    private String orderNo;
    /** 支付单号 */
    private String outTradeNo;
    /** 栏目ID */
    private Long columnId;
    /** 栏目名称 */
    private String columnName;
    /** 票种ID */
    private Long ticketId;
    /** 票种名称 */
    private String ticketName;
    /** 时段ID */
    private Long slotId;
    /** 时段文本 */
    private String timeSlotText;
    /** 预约日期 yyyy-MM-dd */
    private String reserveDate;
    /** 数量 */
    private Integer quantity;
    /** 票种人数（每张票可参观人数） */
    private Integer personCount;
    /** 金额 */
    private BigDecimal amount;
    /** 单价（元），免费票为0 */
    private BigDecimal unitPrice;
    /** 订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款 */
    private Integer orderStatus;
    /** 订单状态文案 */
    private String orderStatusText;
    /** 核销码内容 */
    private String qrCodeContent;
    /** 支付时间 */
    private LocalDateTime payTime;
    /** 核销时间 */
    private LocalDateTime verifyTime;
    /** 过期时间 */
    private LocalDateTime expireTime;
    /** 取消时间 */
    private LocalDateTime cancelTime;
    /** 退款时间 */
    private LocalDateTime refundTime;
    /** 退款金额 */
    private BigDecimal refundAmount;
    /** 参观须知（来自栏目配置） */
    private String visitNotice;
    /** 购票须知（来自页面配置） */
    private String purchaseNotice;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public String getOutTradeNo() { return outTradeNo; }
    public void setOutTradeNo(String outTradeNo) { this.outTradeNo = outTradeNo; }
    public Long getColumnId() { return columnId; }
    public void setColumnId(Long columnId) { this.columnId = columnId; }
    public String getColumnName() { return columnName; }
    public void setColumnName(String columnName) { this.columnName = columnName; }
    public Long getTicketId() { return ticketId; }
    public void setTicketId(Long ticketId) { this.ticketId = ticketId; }
    public String getTicketName() { return ticketName; }
    public void setTicketName(String ticketName) { this.ticketName = ticketName; }
    public Long getSlotId() { return slotId; }
    public void setSlotId(Long slotId) { this.slotId = slotId; }
    public String getTimeSlotText() { return timeSlotText; }
    public void setTimeSlotText(String timeSlotText) { this.timeSlotText = timeSlotText; }
    public String getReserveDate() { return reserveDate; }
    public void setReserveDate(String reserveDate) { this.reserveDate = reserveDate; }
    public Integer getQuantity() { return quantity; }
    public void setQuantity(Integer quantity) { this.quantity = quantity; }
    public Integer getPersonCount() { return personCount; }
    public void setPersonCount(Integer personCount) { this.personCount = personCount; }
    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }
    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }
    public Integer getOrderStatus() { return orderStatus; }
    public void setOrderStatus(Integer orderStatus) { this.orderStatus = orderStatus; }
    public String getOrderStatusText() { return orderStatusText; }
    public void setOrderStatusText(String orderStatusText) { this.orderStatusText = orderStatusText; }
    public String getQrCodeContent() { return qrCodeContent; }
    public void setQrCodeContent(String qrCodeContent) { this.qrCodeContent = qrCodeContent; }
    public LocalDateTime getPayTime() { return payTime; }
    public void setPayTime(LocalDateTime payTime) { this.payTime = payTime; }
    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }
    public LocalDateTime getExpireTime() { return expireTime; }
    public void setExpireTime(LocalDateTime expireTime) { this.expireTime = expireTime; }
    public LocalDateTime getCancelTime() { return cancelTime; }
    public void setCancelTime(LocalDateTime cancelTime) { this.cancelTime = cancelTime; }
    public LocalDateTime getRefundTime() { return refundTime; }
    public void setRefundTime(LocalDateTime refundTime) { this.refundTime = refundTime; }
    public BigDecimal getRefundAmount() { return refundAmount; }
    public void setRefundAmount(BigDecimal refundAmount) { this.refundAmount = refundAmount; }

    public String getVisitNotice() { return visitNotice; }
    public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }
    public String getPurchaseNotice() { return purchaseNotice; }
    public void setPurchaseNotice(String purchaseNotice) { this.purchaseNotice = purchaseNotice; }
}