package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class InvoicingRequest extends BaseUserIdRequest {
    private String returnUrl;
    @JsonProperty("orderIds")
    private List<Long> orderIds;
    @JsonProperty("orderNos")
    private List<String> orderNos;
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

    public List<String> getOrderNos() {
        return orderNos;
    }

    public void setOrderNos(List<String> orderNos) {
        this.orderNos = orderNos;
    }

    @Override
    public String validate() {
        if ((orderIds == null || orderIds.isEmpty()) && (orderNos == null || orderNos.isEmpty())) {
            return "请选择订单id";
        }
        return null;
    }
}
