package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * id集合查询
 */
@Data
public class GetMarketListByIdListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 促销类型[3、团购；]
     */
    @Schema(description = "促销类型[3、团购；]")
    @JsonProperty("MarketType")
    private Integer marketType = 1;

    /**
     * Id集合
     */
    @Schema(description = "Id集合")
    @JsonProperty("IdList")
    private List<Long> idList;

    /**
     * 默认查所有【1、有效；】
     */
    @Schema(description = "默认查所有【1、有效；】")
    @JsonProperty("Status")
    private Integer status = 0;
}
