package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券核销统计数量（分页，每日/每月 数量统计） 出参
 */
@Data
@Schema(description = "券核销统计数量（分页，每日/每月 数量统计） 出参")
public class GetCountUseStatisticsListModel {

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 券模板名
     */
    @JsonProperty("Name")
    @Schema(description = "券模板名")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 券类别
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类别")
    private Integer type;

    /**
     * 总核销量
     */
    @JsonProperty("TotalCount")
    @Schema(description = "总核销量")
    private Long totalCount;

    /**
     * 实体集合
     */
    @JsonProperty("GetCountUseStatisticsOutList")
    @Schema(description = "实体集合")
    private List<GetCountUseStatisticsListOut> getCountUseStatisticsOutList;
}
