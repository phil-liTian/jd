package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 预约子单（每张票一个子单）
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationSubOrder")
public class NJGHReservationSubOrder extends BaseIDEntity {

    /**
     * 主订单ID
     */
    @Field("OrderId")
    private Long orderId;

    /**
     * 主订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 所属栏目ID
     */
    @Field("ColumnId")
    private Long columnId;

    /**
     * 所属栏目名称（冗余存储，避免联表查询）
     */
    @Field("ColumnName")
    private String columnName;

    /**
     * 票种ID
     */
    @Field("TicketId")
    private Long ticketId;

    /**
     * 票种名称
     */
    @Field("TicketName")
    private String ticketName;

    /**
     * 购票用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 预约参观日期（格式：yyyy-MM-dd）
     */
    @Field("ReserveDate")
    private String reserveDate;

    /**
     * 时间段ID
     */
    @Field("SlotId")
    private Long slotId;

    /**
     * 时段文本（如 10:00-11:00）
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
     * 购票用户手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 票种人数（每张票可参观人数）
     */
    @Field("PersonCount")
    private Integer personCount;

    /**
     * 订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款/7部分取消
     */
    @Field("OrderStatus")
    private Integer orderStatus;

    /**
     * 子单金额（元），免费票为0
     */
    @Field("Amount")
    private BigDecimal amount;

    /**
     * 支付完成时间
     */
    @Field("PayTime")
    private LocalDateTime payTime;

    /**
     * 核销时间
     */
    @Field("VerifyTime")
    private LocalDateTime verifyTime;

    /**
     * 退款单ID
     */
    @Field("RefundId")
    private String refundId;

    /**
     * 退款单号
     */
    @Field("RefundNo")
    private String refundNo;

    /**
     * 退款时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;

    /**
     * 退款金额（元），全额退款时等于子单Amount
     */
    @Field("RefundAmount")
    private BigDecimal refundAmount;

    /**
     * 取消时间
     */
    @Field("CancelTime")
    private LocalDateTime cancelTime;

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getColumnId() { return columnId; }
    public void setColumnId(Long columnId) { this.columnId = columnId; }

    public String getColumnName() { return columnName; }
    public void setColumnName(String columnName) { this.columnName = columnName; }

    public Long getTicketId() { return ticketId; }
    public void setTicketId(Long ticketId) { this.ticketId = ticketId; }

    public String getTicketName() { return ticketName; }
    public void setTicketName(String ticketName) { this.ticketName = ticketName; }

    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }

    public String getReserveDate() { return reserveDate; }
    public void setReserveDate(String reserveDate) { this.reserveDate = reserveDate; }

    public Long getSlotId() { return slotId; }
    public void setSlotId(Long slotId) { this.slotId = slotId; }

    public String getTimeSlotText() { return timeSlotText; }
    public void setTimeSlotText(String timeSlotText) { this.timeSlotText = timeSlotText; }
    public LocalDateTime getSlotStartTime() { return slotStartTime; }
    public void setSlotStartTime(LocalDateTime slotStartTime) { this.slotStartTime = slotStartTime; }
    public LocalDateTime getSlotEndTime() { return slotEndTime; }
    public void setSlotEndTime(LocalDateTime slotEndTime) { this.slotEndTime = slotEndTime; }

    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }

    public Integer getPersonCount() { return personCount; }
    public void setPersonCount(Integer personCount) { this.personCount = personCount; }

    public Integer getOrderStatus() { return orderStatus; }
    public void setOrderStatus(Integer orderStatus) { this.orderStatus = orderStatus; }

    public LocalDateTime getPayTime() { return payTime; }
    public void setPayTime(LocalDateTime payTime) { this.payTime = payTime; }

    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }

    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }

    public String getRefundId() { return refundId; }
    public void setRefundId(String refundId) { this.refundId = refundId; }

    public String getRefundNo() { return refundNo; }
    public void setRefundNo(String refundNo) { this.refundNo = refundNo; }

    public LocalDateTime getRefundTime() { return refundTime; }
    public void setRefundTime(LocalDateTime refundTime) { this.refundTime = refundTime; }

    public BigDecimal getRefundAmount() { return refundAmount; }
    public void setRefundAmount(BigDecimal refundAmount) { this.refundAmount = refundAmount; }

    public LocalDateTime getCancelTime() { return cancelTime; }
    public void setCancelTime(LocalDateTime cancelTime) { this.cancelTime = cancelTime; }
}