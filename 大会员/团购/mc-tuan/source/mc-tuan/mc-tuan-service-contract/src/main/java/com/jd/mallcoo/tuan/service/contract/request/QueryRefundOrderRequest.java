package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 通过退款订单号查询退款订单信息
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class QueryRefundOrderRequest extends UserRequestBase {

    /**
     * 退款订单号Id
     */
    @JsonProperty("RefundOrderId")
    @Schema(description = "退款订单号Id")
    private String refundOrderId;
}
