package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "奖励游戏")
public class RewardedGameModel {
    /**
     * 游戏编号
     */
    @JsonProperty("ID")
    @Schema(description = "游戏编号")
    private Long id;

    /**
     * 游戏名称
     */
    @JsonProperty("Name")
    @Schema(description = "游戏名称")
    private String name;

    /**
     * 奖励数量
     */
    @JsonProperty("Count")
    @Schema(description = "奖励数量")
    private Integer count;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private String enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("ExpiredTime")
    @Schema(description = "过期时间")
    private String expiredTime;
}