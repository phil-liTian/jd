package com.jd.mallcoo.custom.contract.request.ghTicket;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderDetailRequest extends BaseMallIDRequest {
    /**
     * 系统订单号
     */
    @ApiModelProperty(value = "系统订单号")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
