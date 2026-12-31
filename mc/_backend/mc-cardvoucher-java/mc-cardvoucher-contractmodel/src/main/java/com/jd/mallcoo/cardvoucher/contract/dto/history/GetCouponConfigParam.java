package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取商场关于卡券系统的配置信息
 */
@Data
@Schema(description = "获取商场关于卡券系统的配置信息")
public class GetCouponConfigParam {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("mallID")
    private Long mallID;
}
