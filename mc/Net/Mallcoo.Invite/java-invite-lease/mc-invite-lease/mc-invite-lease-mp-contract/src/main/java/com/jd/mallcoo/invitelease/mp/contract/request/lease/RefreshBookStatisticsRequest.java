package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

 /**
  * 刷新预约统计请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "刷新预约统计请求")
public class RefreshBookStatisticsRequest extends BaseMallIdRequest {

    /**
     * 用户ID
     */
    @JsonProperty("uid")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 数量
     */
    @JsonProperty("num")
    @Schema(description = "数量")
    private Integer num;

    /**
     * 物品ID
     */
    @JsonProperty("lid")
    @Schema(description = "物品ID")
    private Long lid;
}