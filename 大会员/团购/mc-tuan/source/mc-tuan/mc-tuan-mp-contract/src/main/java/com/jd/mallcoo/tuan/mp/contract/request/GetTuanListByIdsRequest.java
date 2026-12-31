package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class GetTuanListByIdsRequest {

    /**
     * 需要查询的TuanID集合【必填】
     */
    @JsonProperty("TuanIdList")
    @Schema(description = "需要查询的TuanID集合【必填】")
    private List<Long> tuanIdList;

    /**
     * 团购ID
     */
    @JsonProperty("MallId")
    @Schema(description = "团购ID")
    private Long mallId;
}
