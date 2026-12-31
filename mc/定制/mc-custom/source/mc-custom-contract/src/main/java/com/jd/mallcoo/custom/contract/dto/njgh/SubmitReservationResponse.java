package com.jd.mallcoo.custom.contract.dto.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 提交预约响应（C端，统一出参：免费场景 payOrderId 为 null，收费场景返回 payOrderId）
 *
 * @author liuxiaoqing45
 */
public class SubmitReservationResponse {

    @JsonProperty("OrderNo")
    @ApiModelProperty(value = "订单号")
    private String orderNo;

    @JsonProperty("OrderStatus")
    @ApiModelProperty(value = "订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款")
    private Integer orderStatus;

    @JsonProperty("PayOrderId")
    @ApiModelProperty(value = "支付单ID（收费场景返回，C端封装支付组件使用）")
    private String payOrderId;

    @JsonProperty("ExpireTime")
    @ApiModelProperty(value = "支付过期时间（收费场景非空，免费场景为 null）")
    private LocalDateTime expireTime;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }
}