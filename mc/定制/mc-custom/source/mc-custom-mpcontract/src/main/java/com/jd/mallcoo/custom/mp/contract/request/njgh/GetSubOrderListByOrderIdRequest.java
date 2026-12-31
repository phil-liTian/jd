package com.jd.mallcoo.custom.mp.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 根据主单ID获取子单列表请求（B端）
 *
 * @author liuxiaoqing45
 */
public class GetSubOrderListByOrderIdRequest extends BaseMallIDRequest {

    @JsonProperty("OrderId")
    @ApiModelProperty(value = "主订单ID", required = true)
    private Long orderId;

    public Long getOrderId() { return orderId; }
    public void setOrderId(Long orderId) { this.orderId = orderId; }
}