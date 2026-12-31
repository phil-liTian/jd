package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品修改排序请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品修改排序请求")
public class ItemChangeRankRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long id;

    /**
     * 排序值
     */
    @JsonProperty("Rank")
    @Schema(description = "排序值")
    private Integer rank;
}