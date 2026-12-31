package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 团购模型
 */
@Data
@Schema(description = "团购模型")
public class TuanModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 团购分类
     */
    @JsonProperty("CategoryName")
    @Schema(description = "团购分类")
    private String categoryName;

    /**
     * 团购类型
     */
    @JsonProperty("Type")
    @Schema(description = "团购类型")
    private String type;

    /**
     * 团购价
     */
    @JsonProperty("Price")
    @Schema(description = "团购价")
    private Double price;

    /**
     * 库存
     */
    @JsonProperty("Stock")
    @Schema(description = "库存")
    private Integer stock;

    /**
     * 团购开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "团购开始时间")
    private LocalDateTime startTime;

    /**
     * 团购结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "团购结束时间")
    private LocalDateTime endTime;

    /**
     * 展示开始时间
     */
    @JsonProperty("ShowStartTime")
    @Schema(description = "展示开始时间")
    private LocalDateTime showStartTime;

    /**
     * 展示结束时间
     */
    @JsonProperty("ShowEndTime")
    @Schema(description = "展示结束时间")
    private LocalDateTime showEndTime;

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;

    /**
     * 最后修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "最后修改人")
    private String updator;

    /**
     * 状态 1|启用 0|禁用 -1|删除
     *
     * <p>枚举类型: Status</p>
     * <p>枚举值: 1-启用, 0-禁用, -1-删除</p>
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 上下架状态 0|下架 1|上架
     *
     * <p>枚举类型: ShelfStatusType</p>
     * <p>枚举值: 0-下架, 1-上架</p>
     */
    @JsonProperty("ShelfStatus")
    @Schema(description = "上下架状态")
    private Integer shelfStatus;
}
