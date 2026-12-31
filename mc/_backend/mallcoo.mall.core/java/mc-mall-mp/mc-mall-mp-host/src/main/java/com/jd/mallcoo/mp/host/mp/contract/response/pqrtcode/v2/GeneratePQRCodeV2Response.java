package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 生成二维码V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "生成二维码V2响应")
public class GeneratePQRCodeV2Response {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "消息")
    private String message;
}
