package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class GoodsLimitActivityResultModel {

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    @JsonProperty("ID")
    private long ID;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     *
     */
    @Schema(description = "")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 活动分类
     */
    @Schema(description = "活动分类")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 标签名称
     */
    @Schema(description = "标签名称")
    @JsonProperty("TagName")
    private String tagName;

    /**
     * 参加活动商品数量
     */
    @Schema(description = "参加活动商品数量")
    @JsonProperty("GoodsNumber")
    private int goodsNumber;

    /**
     * 创建时间
     */
    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;
}
