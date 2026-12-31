package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 租借归还物品请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "租借归还物品请求")
public class LeaseRemandItemRequest extends BaseMallIdRequest {

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String OrderNo;

    /**
     * 地址ID
     */
    @JsonProperty("AddressId")
    @Schema(description = "地址ID")
    private String AddressId;

    /**
     * 修改人ID
     */
    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long UpdatorID;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String Updator;
}