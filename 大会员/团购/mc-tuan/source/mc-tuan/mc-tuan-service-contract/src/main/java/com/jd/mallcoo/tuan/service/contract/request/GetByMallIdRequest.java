package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询团购促销
 */
@Data
public class GetByMallIdRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;
}
