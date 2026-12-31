package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 模板高宽V2
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@Schema(description = "模板高宽")
public class TemplateWHDTOV2 {

    @Schema(description = "宽度")
    private Integer width;

    @Schema(description = "高度")
    private Integer height;
}
