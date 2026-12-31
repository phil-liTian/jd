package com.jd.mallcoo.invitelease.mp.contract.request.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * OA租借归还物品请求
  */
@Data
@Schema(description = "OA租借归还物品请求")
public class OALeaseRemandItemRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long MallID;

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
