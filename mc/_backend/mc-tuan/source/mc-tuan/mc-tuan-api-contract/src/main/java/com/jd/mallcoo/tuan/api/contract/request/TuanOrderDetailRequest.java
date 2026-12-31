package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import lombok.Data;

@Data
public class TuanOrderDetailRequest extends UserRequestBase {
    /**
     * 订单号
     */
    @JsonProperty("OrderId")
    private String orderId;

    @JsonProperty("CouponFilterStatus")
    private Integer couponFilterStatus;
}
