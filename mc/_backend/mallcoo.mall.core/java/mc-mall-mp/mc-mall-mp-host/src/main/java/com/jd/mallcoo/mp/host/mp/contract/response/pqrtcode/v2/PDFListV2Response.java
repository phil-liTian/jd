package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * PDF列表页面V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "PDF列表页面V2响应")
public class PDFListV2Response {

    @Schema(description = "标题")
    private String title;

    @Schema(description = "商场ID")
    private Long mallId;
}
