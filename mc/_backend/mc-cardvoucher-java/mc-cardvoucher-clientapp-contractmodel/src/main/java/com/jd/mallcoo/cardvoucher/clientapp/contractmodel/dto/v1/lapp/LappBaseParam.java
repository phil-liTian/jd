package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.common.RequestModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 基础参数
 */
@Data
public class LappBaseParam extends RequestModel {

    /**
     * 商场ID【必传】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;
}
