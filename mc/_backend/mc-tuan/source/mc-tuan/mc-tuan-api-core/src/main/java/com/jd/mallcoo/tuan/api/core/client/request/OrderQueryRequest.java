package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 支付单或退款单查询参数
 */
@Data
public class OrderQueryRequest {
    /**
     * 商场Id
     */
    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 支付单号或退款单号
     */
    @Schema(description = "支付单号或退款单号")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * tracing关键字
     */
    public String getSearchKey() {
        return orderNo;
    }
}