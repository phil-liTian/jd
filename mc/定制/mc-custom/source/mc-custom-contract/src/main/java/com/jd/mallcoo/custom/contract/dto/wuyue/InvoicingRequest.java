package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class InvoicingRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "回调URL")
    private String returnUrl;
    @ApiModelProperty(value = "开票订单id")
    private List<Long> orderIds;

    public List<Long> getOrderIds() {
        return orderIds;
    }

    public void setOrderIds(List<Long> orderIds) {
        this.orderIds = orderIds;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    @Override
    public String validate() {
        if (orderIds == null || orderIds.isEmpty()) {
            return "请选择订单id";
        }
        return null;
    }
}
