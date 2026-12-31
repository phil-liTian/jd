package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 租借物品请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "租借物品请求")
public class LeaseItemRequest extends BaseMallIdRequest {
    /**
     * 订单号
     */
    @JsonProperty("orderNo")
    @Schema(description = "订单号")
    private String orderNo;

}