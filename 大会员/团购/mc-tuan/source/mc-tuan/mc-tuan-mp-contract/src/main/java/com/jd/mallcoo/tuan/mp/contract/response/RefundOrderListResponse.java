package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

public class RefundOrderListResponse {

    @Schema(description = "订单ID")
    @JsonProperty("OrderId")
    private String orderId;

    @Schema(description = "团购列表信息")
    @JsonProperty("TuanList")
    private List<TuanOfferDto> tuanList;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public List<TuanOfferDto> getTuanList() {
        return tuanList;
    }

    public void setTuanList(List<TuanOfferDto> tuanList) {
        this.tuanList = tuanList;
    }
}
