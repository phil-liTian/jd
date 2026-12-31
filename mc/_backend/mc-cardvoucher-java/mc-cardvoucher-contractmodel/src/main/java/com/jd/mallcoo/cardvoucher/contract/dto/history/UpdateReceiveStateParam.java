package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改领取状态
 */
@Data
public class UpdateReceiveStateParam {

    /**
     * VCode
     */
    @JsonProperty("vcode")
    @Schema(description = "VCode")
    private String vcode;

    /**
     * 券模板ID
     */
    @JsonProperty("cvrID")
    @Schema(description = "券模板ID")
    private Long cvrID;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
