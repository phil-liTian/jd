package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 检查物品地址请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "检查物品地址请求")
public class CheckItemAddressRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("lid")
    @Schema(description = "物品ID")
    private Long lid;

    /**
     * 地址ID
     */
    @JsonProperty("addressID")
    @Schema(description = "地址ID")
    private String addressID;
}