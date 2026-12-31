package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团分配至商场的可用库存更改接口入参
 */
@Data
@Schema(description = "集团分配至商场的可用库存更改接口入参")
public class OperatingBelongStoreView {

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 集团券模板ID
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID")
    private Long groupRuleID;

    /**
     * 商场券模板ID
     */
    @JsonProperty("MallRuleID")
    @Schema(description = "商场券模板ID")
    private Long mallRuleID;

    /**
     * 调整库存（正数是加，复数是减）
     */
    @JsonProperty("StoreCount")
    @Schema(description = "调整库存（正数是加，复数是减）")
    private Integer storeCount;
}
