package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 团购
 */
@Data
@Schema(description = "团购")
public class TuanModel {
    /**
     * 营销活动id
     */
    @JsonProperty("ID")
    @Schema(description = "营销活动id")
    private Long id;

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    @Schema(description = "活动名称")
    private String name;

    /**
     * 商场id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场id")
    private Long mallId;

    /**
     * 活动规则
     */
    @JsonProperty("Type")
    @Schema(description = "活动规则")
    private Integer type;

    @JsonProperty("txtType")
    private String txtType;

    /**
     * 活动标签
     */
    @JsonProperty("TagName")
    @Schema(description = "活动标签")
    private String tagName;

    /**
     * 活动商品数
     */
    @JsonProperty("GoodsNumber")
    @Schema(description = "活动商品数")
    private String goodsNumber;

    /**
     * 奖励数量
     */
    @JsonProperty("Count")
    @Schema(description = "奖励数量")
    private Integer count;
}