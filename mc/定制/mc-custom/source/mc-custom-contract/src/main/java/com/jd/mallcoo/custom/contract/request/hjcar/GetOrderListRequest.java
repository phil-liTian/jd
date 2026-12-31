package com.jd.mallcoo.custom.contract.request.hjcar;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderListRequest extends BasePageRequest {
    @ApiModelProperty(value = "用户id")
    private long userId;

    @ApiModelProperty(value = "订单状态")
    private Integer orderState;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public Integer getOrderState() {
        return orderState;
    }

    public void setOrderState(Integer orderState) {
        this.orderState = orderState;
    }
}
