package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品状态请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品状态请求")
public class ItemStatusRequest extends BaseMallIdRequest {

    /**
     * 物品ID
     */
    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long ID;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer Status;
}