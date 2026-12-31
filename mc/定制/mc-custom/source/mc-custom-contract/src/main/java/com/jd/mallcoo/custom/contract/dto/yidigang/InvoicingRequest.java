package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.util.List;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class InvoicingRequest extends BaseMallIDRequest {
    private String returnUrl;
    @JsonProperty("orderIds")
    private List<Long> orderIds;

    public List<Long> getOrderIds() {
        return orderIds;
    }

    @JsonProperty("orderIds")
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
