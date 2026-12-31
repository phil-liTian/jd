package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "库存地址")
public class StockAddressModel {

    @JsonProperty("AddressId")
    @Schema(description = "地址ID")
    private String addressId;

    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    @JsonProperty("Count")
    @Schema(description = "库存数量")
    private Integer count;

    @JsonProperty("IsDefault")
    @Schema(description = "是否默认")
    private Integer IsDefault;
}