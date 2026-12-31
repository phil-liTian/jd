package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 查询订单信息
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class QueryOrderParam extends UserRequestBase {

    /**
     * 团购订单号
     */
    @JsonProperty("OrderId")
    @Schema(description = "团购订单号")
    private String orderId;
}
