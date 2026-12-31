package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 批量查询券状态【第三方平台专用】 入参
 */
@Data
public class GetBatchUseStateByVCodeModel {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     * <p>枚举值: 0-None, 1-Used, 2-Expire, 3-Normal, 4-Donation, 5-GroupbuyCancel, 6-Abandoned</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;
}
