package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 投放券
 */
@Data
@Schema(description = "投放券")
public class PutInCouponModel {
    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 剩余量
     */
    @JsonProperty("RemainCount")
    @Schema(description = "剩余量")
    private Integer remainCount;

    /**
     * 派发数量
     */
    @JsonProperty("RewardCount")
    @Schema(description = "派发数量")
    private Integer rewardCount;

    /**
     * 有效期
     */
    @JsonProperty("YXQ")
    @Schema(description = "有效期")
    private String yXQ;
}