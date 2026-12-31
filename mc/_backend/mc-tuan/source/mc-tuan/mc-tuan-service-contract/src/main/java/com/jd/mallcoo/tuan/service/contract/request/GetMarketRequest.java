package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

@EqualsAndHashCode(callSuper = true)
@Data
public class GetMarketRequest extends BasePageRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 促销类型[3、团购]
     */
    @Schema(description = "促销类型[3、团购]")
    @JsonProperty("MarketType")
    private Integer marketType = 3;

    /**
     * 商户集合
     */
    @Schema(description = "商户集合")
    @JsonProperty("ShopIdList")
    private List<Long> shopIdList = null;
}
