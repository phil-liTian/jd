package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 团购列表返回
 */
@Data
public class TuanListModelItem {

    /**
     * 编号
     */
    @Schema(description = "编号")
    @JsonProperty("Id")
    private Long id;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 类型
     * 1、团购；2、拼团；3、秒杀
     */
    @Schema(description = "类型 1、团购；2、拼团；3、秒杀")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 分类名称
     */
    @Schema(description = "分类名称")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 开始时间
     */
    @Schema(description = "开始时间")
    @JsonProperty("StartTime")
    private String startTime;

    /**
     * 开始时间戳
     */
    @Schema(description = "开始时间戳")
    @JsonProperty("StarTimeStamp")
    private Long starTimeStamp;

    /**
     * 结束时间
     */
    @Schema(description = "结束时间")
    @JsonProperty("EndTime")
    private String endTime;

    /**
     * 结束时间戳
     */
    @Schema(description = "结束时间戳")
    @JsonProperty("EndTimeStamp")
    private Long endTimeStamp;

    /**
     * 市场价
     */
    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    /**
     * 团购价
     */
    @Schema(description = "团购价")
    @JsonProperty("Price")
    private BigDecimal price;

    /**
     * 大图
     */
    @Schema(description = "大图")
    @JsonProperty("BigImage")
    private String bigImage;

    /**
     * 小图
     */
    @Schema(description = "小图")
    @JsonProperty("SmallImage")
    private String smallImage;

    /**
     * 团购状态 (1：即将开始；2:进行中；3：已结束)
     */
    @Schema(description = "团购状态 (1：即将开始；2:进行中；3：已结束)")
    @JsonProperty("TuanStatus")
    private Integer tuanStatus;

    /**
     * 标签列表
     */
    @Schema(description = "标签列表")
    @JsonProperty("Remarks")
    private List<TuanLabelItem> remarks;
}
