package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity.GetUseStatisticsList_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取券核销统计列表（分页，支持按照券名称来查询） 出参
 */
@Data
@Schema(description = "获取券核销统计列表出参")
public class GetUseStatisticsListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    @JsonProperty("GetUseStatisticsOutList")
    @Schema(description = "实体集合")
    private List<GetUseStatisticsList_Out> getUseStatisticsOutList;
}
