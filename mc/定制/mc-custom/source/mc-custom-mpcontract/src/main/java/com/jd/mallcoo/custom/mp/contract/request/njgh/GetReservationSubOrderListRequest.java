package com.jd.mallcoo.custom.mp.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 预约子单列表查询请求（B端）
 *
 * @author liuxiaoqing45
 */
public class GetReservationSubOrderListRequest extends BaseMallIDRequest {

    @JsonProperty("OrderNo")
    @ApiModelProperty(value = "订单号（精确，可选）")
    private String orderNo;

    @JsonProperty("OrderStatus")
    @ApiModelProperty(value = "子单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款/10部分核销，可选")
    private Integer orderStatus;

    @JsonProperty("ReserveDateStart")
    @ApiModelProperty(value = "预约日期起（yyyy-MM-dd，可选）")
    private String reserveDateStart;

    @JsonProperty("ReserveDateEnd")
    @ApiModelProperty(value = "预约日期止（yyyy-MM-dd，可选）")
    private String reserveDateEnd;

    @JsonProperty("TimeSlotText")
    @ApiModelProperty(value = "时段文本（可选）")
    private String timeSlotText;

    @JsonProperty("Mobile")
    @ApiModelProperty(value = "预约手机号（精确，可选，需从主单关联）")
    private String mobile;

    @JsonProperty("Id")
    @ApiModelProperty(value = "子单ID（可选）")
    private Long id;

    @JsonProperty("UserId")
    @ApiModelProperty(value = "购票用户ID（可选）")
    private Long userId;

    @JsonProperty("ColumnName")
    @ApiModelProperty(value = "栏目名称（可选）")
    private String columnName;

    @JsonProperty("CreateTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "下单时间起（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime createTimeStart;

    @JsonProperty("CreateTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "下单时间止（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime createTimeEnd;

    @JsonProperty("PayTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "支付完成时间起（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime payTimeStart;

    @JsonProperty("PayTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "支付完成时间止（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime payTimeEnd;

    @JsonProperty("RefundTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "退款完成时间起（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime refundTimeStart;

    @JsonProperty("RefundTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "退款完成时间止（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime refundTimeEnd;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public Integer getOrderStatus() { return orderStatus; }
    public void setOrderStatus(Integer orderStatus) { this.orderStatus = orderStatus; }
    public String getReserveDateStart() { return reserveDateStart; }
    public void setReserveDateStart(String reserveDateStart) { this.reserveDateStart = reserveDateStart; }
    public String getReserveDateEnd() { return reserveDateEnd; }
    public void setReserveDateEnd(String reserveDateEnd) { this.reserveDateEnd = reserveDateEnd; }
    public String getTimeSlotText() { return timeSlotText; }
    public void setTimeSlotText(String timeSlotText) { this.timeSlotText = timeSlotText; }
    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }
    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }
    public String getColumnName() { return columnName; }
    public void setColumnName(String columnName) { this.columnName = columnName; }
    public LocalDateTime getCreateTimeStart() { return createTimeStart; }
    public void setCreateTimeStart(LocalDateTime createTimeStart) { this.createTimeStart = createTimeStart; }
    public LocalDateTime getCreateTimeEnd() { return createTimeEnd; }
    public void setCreateTimeEnd(LocalDateTime createTimeEnd) { this.createTimeEnd = createTimeEnd; }
    public LocalDateTime getPayTimeStart() { return payTimeStart; }
    public void setPayTimeStart(LocalDateTime payTimeStart) { this.payTimeStart = payTimeStart; }
    public LocalDateTime getPayTimeEnd() { return payTimeEnd; }
    public void setPayTimeEnd(LocalDateTime payTimeEnd) { this.payTimeEnd = payTimeEnd; }
    public LocalDateTime getRefundTimeStart() { return refundTimeStart; }
    public void setRefundTimeStart(LocalDateTime refundTimeStart) { this.refundTimeStart = refundTimeStart; }
    public LocalDateTime getRefundTimeEnd() { return refundTimeEnd; }
    public void setRefundTimeEnd(LocalDateTime refundTimeEnd) { this.refundTimeEnd = refundTimeEnd; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}