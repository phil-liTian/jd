package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 归还物品请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "归还物品请求")
public class RemandItemRequest extends BaseMallIdRequest {

    /**
     * 订单号
     */
    @JsonProperty("orderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 地址ID
     */
    @JsonProperty("addressId")
    @Schema(description = "地址ID")
    private String addressId;

}