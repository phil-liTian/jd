package com.jd.mallcoo.custom.contract.request.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/11/14
 */
public class CancelReserveRequest extends BaseMallIDRequest {

    @JsonProperty(value = "OrderId")
    @ApiModelProperty(value = "订单ID",name = "LastId")
    private  long orderId;

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }
}
