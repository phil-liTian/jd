package com.jd.paas.custom.mp.contract.response.dto.point;

import io.swagger.annotations.ApiModelProperty;

public class ConsumptionDeductionResponse {
    @ApiModelProperty("订单编号")
    private String orderNo;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    @ApiModelProperty(value = "订单ID")
    private long orderID;

    public long getOrderID() {
        return orderID;
    }

    public void setOrderID(long orderID) {
        this.orderID = orderID;
    }


    @ApiModelProperty(value = "项目ID")
    private long mallID;

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
