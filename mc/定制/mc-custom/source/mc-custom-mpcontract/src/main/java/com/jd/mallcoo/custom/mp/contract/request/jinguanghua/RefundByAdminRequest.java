package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.xmlbeans.impl.jam.JProperty;

public class RefundByAdminRequest extends IdRequest {

    @ApiModelProperty(value = "购买单号")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    /**
     * 订单类型：1：订单；2：退款单
     */
    @ApiModelProperty(value = "订单类型：1：订单；2：退款单")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
