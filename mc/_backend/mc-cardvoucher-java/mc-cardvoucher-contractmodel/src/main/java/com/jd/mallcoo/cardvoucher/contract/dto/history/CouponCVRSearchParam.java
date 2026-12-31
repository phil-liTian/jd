package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券模板信息查询
 */
@Data
public class CouponCVRSearchParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrID;
}
