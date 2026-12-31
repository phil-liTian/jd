package com.jd.mallcoo.custom.contract.dto.njgh;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 南京光环来宾楼 - 子单详情 DTO（C端）
 *
 * @author liuxiaoqing45
 */
public class NJGHSubOrderDetailDto {

    /** 子单ID */
    private Long id;
    /** 主订单ID */
    private Long orderId;
    /** 主订单号 */
    private String orderNo;
    /** 所属栏目ID */
    private Long columnId;
    /** 所属栏目名称 */
    private String columnName;
    /** 票种ID */
    private Long ticketId;
    /** 票种名称 */
    private String ticketName;
    /** 购票用户ID */
    private Long userId;
    /** 预约日期 yyyy-MM-dd */
    private String reserveDate;
    /** 时段ID */
    private Long slotId;
    /** 时段文本（如 10:00-11:00） */
    private String timeSlotText;
    /** 时段开始时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime slotStartTime;
    /** 时段结束时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime slotEndTime;
    /** 票种人数（每张票可参观人数） */
    private Integer personCount;
    /** 子单金额（元），免费票为0 */
    private BigDecimal amount;
    /** 单价（元），来自主单，免费票为0 */
    private BigDecimal unitPrice;
    /** 订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款/7部分取消 */
    private Integer orderStatus;
    /** 订单状态文案 */
    private String orderStatusText;
    /** 核销时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime verifyTime;
    /** 退款时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;
    /** 取消时间 */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime cancelTime;
    /** 唯一码列表 */
    private List<NJGHReservationSubOrderCodeDto> codes;
    /** 参观须知（来自栏目配置） */
    private String visitNotice;
    /** 购票须知（来自页面配置） */
    private String purchaseNotice;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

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

    public LocalDateTime getVerifyTime() { return verifyTime; }
    public void setVerifyTime(LocalDateTime verifyTime) { this.verifyTime = verifyTime; }

    public LocalDateTime getRefundTime() { return refundTime; }
    public void setRefundTime(LocalDateTime refundTime) { this.refundTime = refundTime; }

    public LocalDateTime getCancelTime() { return cancelTime; }
    public void setCancelTime(LocalDateTime cancelTime) { this.cancelTime = cancelTime; }

    public List<NJGHReservationSubOrderCodeDto> getCodes() { return codes; }
    public void setCodes(List<NJGHReservationSubOrderCodeDto> codes) { this.codes = codes; }

    public String getVisitNotice() { return visitNotice; }
    public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }

    public String getPurchaseNotice() { return purchaseNotice; }
    public void setPurchaseNotice(String purchaseNotice) { this.purchaseNotice = purchaseNotice; }
}