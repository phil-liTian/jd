package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 奖励游戏
 */
@Data
@Schema(description = "奖励游戏")
public class RewardGameModel {
    /**
     * 游戏编号
     */
    @JsonProperty("ID")
    @Schema(description = "游戏编号")
    private Long id;

    /**
     * 游戏类型
     */
    @JsonProperty("TypeName")
    @Schema(description = "游戏类型")
    private String typeName;

    /**
     * 游戏名称
     */
    @JsonProperty("Name")
    @Schema(description = "游戏名称")
    private String name;

    /**
     * 有效期-开始
     */
    @JsonProperty("EStartTime")
    @Schema(description = "有效期-开始")
    private String eStartTime;

    /**
     * 有效期-结束
     */
    @JsonProperty("EEndTime")
    @Schema(description = "有效期-结束")
    private String eEndTime;

    /**
     * 机会数
     */
    @JsonProperty("RewardCount")
    @Schema(description = "机会数")
    private Integer rewardCount;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 游戏地址
     */
    @JsonProperty("Url")
    @Schema(description = "游戏地址")
    private String url;
}