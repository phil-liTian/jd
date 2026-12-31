package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CancelStoredCardOrderRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "订单ID")
    private long orderID;

    public long getOrderID() {
        return orderID;
    }

    public void setOrderID(long orderID) {
        this.orderID = orderID;
    }

}
