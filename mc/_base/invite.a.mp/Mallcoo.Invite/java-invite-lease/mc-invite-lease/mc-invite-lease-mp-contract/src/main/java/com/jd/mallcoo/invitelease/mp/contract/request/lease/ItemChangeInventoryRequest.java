package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品修改库存请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品修改库存请求")
public class ItemChangeInventoryRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("id")
    @Schema(description = "物品ID")
    private Long id;

    /**
     * 数量
     */
    @JsonProperty("num")
    @Schema(description = "数量")
    private Integer num;
}