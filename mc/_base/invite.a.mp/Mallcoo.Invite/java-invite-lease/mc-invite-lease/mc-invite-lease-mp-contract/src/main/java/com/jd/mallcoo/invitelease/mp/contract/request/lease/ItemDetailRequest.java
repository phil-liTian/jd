package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品详情请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品详情请求")
public class ItemDetailRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("id")
    @Schema(description = "物品ID")
    private Long id;
}