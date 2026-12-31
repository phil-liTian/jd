package com.jd.mallcoo.cardvoucher.dto.v1.rule.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 获取指定集团券模板下分配到商场的券模板基础信息 接口回参
 */
@Data
@Schema(description = "获取指定集团券模板下分配到商场的券模板基础信息 接口回参")
public class GetDistributionForGroupRuleModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场券模板编号
     */
    @JsonProperty("MallRuleNo")
    @Schema(description = "商场券模板编号")
    private String mallRuleNo;

    /**
     * 库存总数
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "剩余库存")
    private Integer storeOverCount;
}
