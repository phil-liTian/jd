package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 获取订单物品库存地点请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取订单物品库存地点请求")
public class GetLeaseItemOrderStockAddressRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("lid")
    @Schema(description = "物品ID")
    private Long lid;

    /**
     * 订单编号
     */
    @JsonProperty("oid")
    @Schema(description = "订单编号")
    private String orderNo;
}