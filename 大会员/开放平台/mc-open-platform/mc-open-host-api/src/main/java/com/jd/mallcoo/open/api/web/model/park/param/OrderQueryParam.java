package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 订单查询参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class OrderQueryParam {

    /**
     * 订单交易号
     */
    @JsonProperty("OrderTradeNo")
    private String orderTradeNo;
}
