package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置模板页面V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "设置模板页面V2响应")
public class SetTempContentV2Response {

    @Schema(description = "小票二维码ID")
    private Long smallTicketQrCodeId;

    @Schema(description = "商场ID")
    private Long mallId;
}
