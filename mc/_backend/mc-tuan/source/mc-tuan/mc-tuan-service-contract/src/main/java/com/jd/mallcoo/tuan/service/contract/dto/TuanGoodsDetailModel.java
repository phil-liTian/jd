package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 团购商品列表
 */
@Data
public class TuanGoodsDetailModel {

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    @JsonProperty("TuanID")
    private long tuanID;

    /**
     * 团购名称
     */
    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    /**
     * 团购分类名称
     */
    @Schema(description = "团购分类名称")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 团购类型名称
     */
    @Schema(description = "团购类型名称")
    @JsonProperty("TuanTypeName")
    private String tuanTypeName;

    /**
     * 团购状态描述
     */
    @Schema(description = "团购状态描述")
    @JsonProperty("TuanStatusDesc")
    private String tuanStatusDesc;

    /**
     * 状态
     */
    @Schema(description = "状态")
    @JsonProperty("TuanStatus")
    private Integer tuanStatus;

    /**
     * 上下架状态描述
     */
    @Schema(description = "上下架状态描述")
    @JsonProperty("ShelfStatusDesc")
    private String shelfStatusDesc;

    /**
     * 上下架状态[1|上架，0|下架]
     */
    @Schema(description = "上下架状态[1|上架，0|下架]")
    @JsonProperty("ShelfStatus")
    private Integer shelfStatus;

    /**
     * 团购价
     */
    @Schema(description = "团购价")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

    /**
     * 当前库存
     */
    @Schema(description = "当前库存")
    @JsonProperty("TuanStock")
    private int tuanStock;

    /**
     * 团购开始时间
     */
    @Schema(description = "团购开始时间")
    @JsonProperty("TuanBeginTime")
    private String tuanBeginTime;

    /**
     * 团购结束时间
     */
    @Schema(description = "团购结束时间")
    @JsonProperty("TuanEndTime")
    private String tuanEndTime;

    /**
     *
     */
    @Schema(description = "")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 团购商品详情链接地址
     */
    @Schema(description = "团购商品详情链接地址")
    @JsonProperty("GoodsDetailUrl")
    private String goodsDetailUrl;
}
