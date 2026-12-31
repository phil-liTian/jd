package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取业态与商户信息【C端接口】
 */
@Data
@Schema(description = "获取业态与商户信息【C端接口】")
public class GetShopAndCommercialType_LappParam {

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    @JsonProperty("cvrID")
    private Long cvrID;
}
