package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity.GetDetailSendStatisticsListOut;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 券发放统计明细（分页，每日发放明细） 出参
 */
@Data
public class GetDetailSendStatisticsListModel {

    /**
     * 券发放统计明细 实体
     * key：所属日期
     * value：该所属日期下对应的发放券集合
     */
    @JsonProperty("GetDetailSendStatisticsDic")
    @Schema(description = "券发放统计明细 实体，key：所属日期，value：该所属日期下对应的发放券集合")
    private Map<String, List<GetDetailSendStatisticsListOut>> getDetailSendStatisticsDic;
}
