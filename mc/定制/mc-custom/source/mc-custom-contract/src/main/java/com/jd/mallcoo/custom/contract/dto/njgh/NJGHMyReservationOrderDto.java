package com.jd.mallcoo.custom.contract.dto.njgh;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 南京光环来宾楼 - 我的预约订单 DTO（C端）
 *
 * @author liuxiaoqing45
 */
public class NJGHMyReservationOrderDto {

    /** 订单ID */
    private Long id;
    /** 订单号 */
    private String orderNo;
    /** 栏目ID */
    private Long columnId;
    /** 栏目名称（订单冗余存储） */
    private String columnName;
    /** 票种ID */
    private Long ticketId;
    /** 票种名称（订单冗余存储） */
    private String ticketName;
    /** 时段ID */
    private Long slotId;
    /** 时段文本（订单冗余存储，如 10:00-11:00） */
    private String timeSlotText;
    /** 预约日期 yyyy-MM-dd */
    private String reserveDate;
    /** 数量 */
    private Integer quantity;
    /** 票种人数（每张票可参观人数） */
    private Integer personCount;
    /** 金额 */
    private BigDecimal amount;
    /** 订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款 */
    private Integer orderStatus;
    /** 订单状态文案 */
    private String orderStatusText;
    /** 核销码内容（待核销时用于展示二维码） */
    private String qrCodeContent;
    /** 支付时间 */
    private LocalDateTime payTime;
    /** 核销时间 */
    private LocalDateTime verifyTime;
    /** 过期时间 */
    private LocalDateTime expireTime;

    /** 子单列表（含唯一码） */
    private List<NJGHReservationSubOrderDto> subOrders;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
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

    public List<NJGHReservationSubOrderDto> getSubOrders() { return subOrders; }
    public void setSubOrders(List<NJGHReservationSubOrderDto> subOrders) { this.subOrders = subOrders; }
}