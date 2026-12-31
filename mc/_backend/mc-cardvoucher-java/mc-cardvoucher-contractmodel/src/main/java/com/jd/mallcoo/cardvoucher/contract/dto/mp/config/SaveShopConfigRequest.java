package com.jd.mallcoo.cardvoucher.contract.dto.mp.config;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存商户券基础配置
 */
@Data
@Schema(description = "保存商户券基础配置")
public class SaveShopConfigRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 是否开启商户券审核
     */
    @Schema(description = "是否开启商户券审核")
    @JsonProperty("IsAuditShopRule")
    private Boolean IsAuditShopRule;
}
