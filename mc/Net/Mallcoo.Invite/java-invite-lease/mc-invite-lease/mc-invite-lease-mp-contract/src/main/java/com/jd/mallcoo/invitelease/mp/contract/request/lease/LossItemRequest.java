package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 物品遗失请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "物品遗失请求")
public class LossItemRequest extends BaseMallIdRequest {

    /**
     * 订单号
     */
    @JsonProperty("orderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 遗失备注
     */
    @JsonProperty("lossRemark")
    @Schema(description = "遗失备注")
    private String lossRemark;
}