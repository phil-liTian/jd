package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团券分配商场结果DTO
 */
@Data
@Schema(description = "集团券分配商场结果DTO")
public class GetRuleDistribPageModel {

    /**
     * 券模板主键ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模板主键ID")
    private Long ruleID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 已分配至商场库存
     */
    @JsonProperty("StoreCount")
    @Schema(description = "已分配至商场库存")
    private Long storeCount;

    /**
     * 商场剩余可用库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "商场剩余可用库存")
    private Long storeOverCount;
}
