package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 查询我的预约订单请求（C端）
 *
 * @author liuxiaoqing45
 */
public class GetMyReservationOrdersRequest extends BaseUserIdRequest {

    @JsonProperty("OrderStatus")
    @ApiModelProperty(value = "订单状态：1待支付/2待核销/3已核销/4已取消/5已过期/6已退款，可选")
    private Integer orderStatus;

    public Integer getOrderStatus() { return orderStatus; }
    public void setOrderStatus(Integer orderStatus) { this.orderStatus = orderStatus; }
}