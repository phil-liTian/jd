package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取券模板列表分页接口 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetRulePageRequest extends BaseParam {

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
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 当前页码，从1开始
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码，从1开始")
    private Integer pageIndex;

    /**
     * 每页条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页条数")
    private Integer pageSize;

    /**
     * 是否查看有可用库存的券模板
     */
    @JsonProperty("IsStock")
    @Schema(description = "是否查看有可用库存的券模板")
    private Boolean isStock;
}
