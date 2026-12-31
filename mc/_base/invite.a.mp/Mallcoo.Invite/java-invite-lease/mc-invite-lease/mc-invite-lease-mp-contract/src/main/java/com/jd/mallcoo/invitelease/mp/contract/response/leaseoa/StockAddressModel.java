package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 租借物品领取地点
  */
@Data
@Schema(description = "租借物品领取地点")
public class StockAddressModel {
    /**
     * 地址ID
     */
    @JsonProperty("AddressId")
    @Schema(description = "地址ID")
    private String addressId;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 数量
     */
    @JsonProperty("Count")
    @Schema(description = "数量")
    private Integer count;

    /**
     * 是否默认
     */
    @JsonProperty("IsDefault")
    @Schema(description = "是否默认")
    private Integer isDefault;
}
