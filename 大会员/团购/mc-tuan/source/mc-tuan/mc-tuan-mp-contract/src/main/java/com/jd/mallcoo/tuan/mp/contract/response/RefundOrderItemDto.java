package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

@Schema(description = "退款单详情DTO")
public class RefundOrderItemDto {

    @Schema(description = "主键ID")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "订单详情Id")
    @JsonProperty("OrderItemId")
    private String orderItemId;

    @Schema(description = "退款单Id")
    @JsonProperty("RefundOrderId")
    private String refundOrderId;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getOrderItemId() {
        return orderItemId;
    }

    public void setOrderItemId(String orderItemId) {
        this.orderItemId = orderItemId;
    }

    public String getRefundOrderId() {
        return refundOrderId;
    }

    public void setRefundOrderId(String refundOrderId) {
        this.refundOrderId = refundOrderId;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}