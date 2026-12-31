package com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 获取券核销统计列表（分页，支持按照券名称来查询） 实体
 */
@Data
@Schema(description = "获取券核销统计列表（分页，支持按照券名称来查询） 实体")
public class GetUseStatisticsList_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券副标题
     */
    @JsonProperty("SubTitle")
    @Schema(description = "券副标题")
    private String subTitle;

    /**
     * 券类型
     * <p>枚举类型: CardVoucherType</p>
     * <p>枚举值: 1-代金券, 2-折扣券, 3-兑换券, 4-优惠券, 5-停车券, 6-团购券, 7-入场券</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类型")
    private Integer type;
}
