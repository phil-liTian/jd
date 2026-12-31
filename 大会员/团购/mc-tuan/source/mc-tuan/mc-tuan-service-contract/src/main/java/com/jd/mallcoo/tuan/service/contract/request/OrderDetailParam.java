package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 团购明细参数
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class OrderDetailParam extends UserRequestBase {

    /**
     * 订单明细单号(券三级ID)
     */
    @JsonProperty("OrderItemId")
    @Schema(description = "订单明细单号(券三级ID)")
    private String orderItemId;
}
