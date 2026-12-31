package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
public class TuanActivityParam extends BasePageRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 营销活动名称
     */
    @JsonProperty("Name")
    @Schema(description = "营销活动名称")
    private String name;

    /**
     * 商品限购类型(按商品种类和按购买机会)
     */
    @JsonProperty("GoodsLimitType")
    @Schema(description = "商品限购类型(按商品种类和按购买机会)")
    private Integer goodsLimitType;

    /**
     * 团购活动分类
     */
    @JsonProperty("Type")
    @Schema(description = "团购活动分类")
    private Integer type;
}
