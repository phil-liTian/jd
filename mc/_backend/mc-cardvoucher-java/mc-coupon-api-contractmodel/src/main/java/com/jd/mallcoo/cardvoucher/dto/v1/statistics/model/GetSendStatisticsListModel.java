package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取券发放统计列表 出参
 */
@Data
@Schema(description = "获取券发放统计列表出参")
public class GetSendStatisticsListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券发放统计信息列表
     */
    @Schema(description = "券发放统计信息列表")
    @JsonProperty("GetSendStatisticsOutList")
    private List<GetSendStatisticsListOut> getSendStatisticsOutList;
}
