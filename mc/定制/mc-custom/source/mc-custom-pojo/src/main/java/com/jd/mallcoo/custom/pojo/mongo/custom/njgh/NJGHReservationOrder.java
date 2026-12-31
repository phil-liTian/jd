package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 参观预约订单
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationOrder")
public class NJGHReservationOrder extends BaseIDEntity {

    /**
     * 系统订单号（全局唯一，例如：NJGH + 时间戳 + 序列）
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 支付中心外部交易号（对账用）
     */
    @Field("OutTradeNo")
    private String outTradeNo;

    /**
     * 所属栏目ID
     */
    @Field("ColumnId")
    private Long columnId;

    /**
     * 栏目名称（下单时冗余存储，避免联表查询）
     */
    @Field("ColumnName")
    private String columnName;

    /**
     * 票种ID
     */
    @Field("TicketId")
    private Long ticketId;

    /**
     * 票种名称（下单时冗余存储）
     */
    @Field("TicketName")
    private String ticketName;

    /**
     * 时间段ID
     */
    @Field("SlotId")
    private Long slotId;

    /**
     * 时段文本（下单时冗余存储，如 10:00-11:00）
     */
    @Field("TimeSlotText")
    private String timeSlotText;

    /**
     * 时段开始时间（下单时冗余存储，如 2025-01-15T10:00:00）
     */
    @Field("SlotStartTime")
    private LocalDateTime slotStartTime;

    /**
     * 时段结束时间（下单时冗余存储，如 2025-01-15T11:00:00）
     */
    @Field("SlotEndTime")
    private LocalDateTime slotEndTime;

    /**
     * 购票用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 联系手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 预约参观日期（格式：yyyy-MM-dd）
     */
    @Field("ReserveDate")
    private String reserveDate;

    /**
     * 购票数量
     */
    @Field("Quantity")
    private Integer quantity;

    /**
     * 票种人数（下单时冗余存储，每张票可参观人数）
     */
    @Field("PersonCount")
    private Integer personCount;

    /**
     * 支付总金额（元），免费票为0
     */
    @Field("Amount")
    private BigDecimal amount;

    /**
     * 单价（元），下单时冗余存储，免费票为0
     */
    @Field("UnitPrice")
    private BigDecimal unitPrice;

    /**
     * 订单状态：1=待支付，2=待核销，3=已核销，4=已取消，5=已过期，6=已退款，7=部分取消
     * 参见 NJGHOrderStatusEnum
     */
    @Field("OrderStatus")
    private Integer orderStatus;

    /**
     * 支付时间
     */
    @Field("PayTime")
    private LocalDateTime payTime;

    /**
     * 核销时间
     */
    @Field("VerifyTime")
    private LocalDateTime verifyTime;

    /**
     * 核销码（用于展示二维码，UUID或订单号派生）
     */
    @Field("QrCodeContent")
    private String qrCodeContent;

    /**
     * 退款单ID
     */
    @Field("RefundId")
    private String refundId;

    /**
     * 退款时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

    /**
     * 退款金额
     */
    @Field("RefundAmount")
    private BigDecimal refundAmount;

    /**
     * 取消时间
     */
    @Field("CancelTime")
    private LocalDateTime cancelTime;

    /**
     * 过期时间（下单后20分钟，未支付自动取消）
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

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
    public LocalDateTime getSlotStartTime() { return slotStartTime; }
    public void setSlotStartTime(LocalDateTime slotStartTime) { this.slotStartTime = slotStartTime; }
    public LocalDateTime getSlotEndTime() { return slotEndTime; }
    public void setSlotEndTime(LocalDateTime slotEndTime) { this.slotEndTime = slotEndTime; }

    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }

    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }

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

    public LocalDateTime getPayTime() { return payTime; }
    public void setPayTime(LocalDateTime payTime) { this.payTime = payTime; }

    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }

    public String getQrCodeContent() { return qrCodeContent; }
    public void setQrCodeContent(String qrCodeContent) { this.qrCodeContent = qrCodeContent; }

    public String getRefundId() { return refundId; }
    public void setRefundId(String refundId) { this.refundId = refundId; }

    public LocalDateTime getRefundTime() { return refundTime; }
    public void setRefundTime(LocalDateTime refundTime) { this.refundTime = refundTime; }

    public BigDecimal getRefundAmount() { return refundAmount; }
    public void setRefundAmount(BigDecimal refundAmount) { this.refundAmount = refundAmount; }

    public LocalDateTime getCancelTime() { return cancelTime; }
    public void setCancelTime(LocalDateTime cancelTime) { this.cancelTime = cancelTime; }

    public LocalDateTime getExpireTime() { return expireTime; }
    public void setExpireTime(LocalDateTime expireTime) { this.expireTime = expireTime; }
}