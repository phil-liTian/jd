package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 操作券模板库存 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class OperatingRuleStoreRequest extends BaseParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "券模板ID")
    private Long id;

    /**
     * 增减的库存（增加是正数，减少是负数）
     */
    @JsonProperty("StoreCount")
    @Schema(description = "增减的库存（增加是正数，减少是负数）")
    private Integer storeCount;
}
