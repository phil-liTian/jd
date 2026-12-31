package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 获取券模板与对应投放库存信息 Model
 */
@Data
@Schema(description = "获取券模板与对应投放库存信息Model")
public class GetPutInCouponRuleManageModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private Long picmID;

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private Long cvrID;

    /**
     * 券模板名称
     */
    @Schema(description = "券模板名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 券类型
     */
    @Schema(description = "券类型")
    @JsonProperty("CardVoucherType")
    private Integer cardVoucherType;

    /**
     * 库存数量
     */
    @Schema(description = "库存数量")
    @JsonProperty("StockCount")
    private Integer stockCount;

    /**
     * 已领取数量
     */
    @Schema(description = "已领取数量")
    @JsonProperty("ReceivedCount")
    private Integer receivedCount;

    /**
     * 剩余数量
     */
    @Schema(description = "剩余数量")
    @JsonProperty("RemainCount")
    private Integer remainCount;

    /**
     * 券面值
     */
    @Schema(description = "券面值")
    @JsonProperty("ParValue")
    private BigDecimal parValue;

    /**
     * 开始时间
     */
    @Schema(description = "开始时间")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Schema(description = "结束时间")
    @JsonProperty("EndTime")
    private LocalDateTime endTime;
}
