package com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 模板内容V2
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "模板内容")
public class TemplateContentDTOV2 {

    @Schema(description = "纸张高宽")
    private TemplateWHDTOV2 paperWH;

    @Schema(description = "二维码高宽")
    private TemplateWHDTOV2 qrScanWH;

    @Schema(description = "Logo高宽")
    private TemplateWHDTOV2 logoScaleWH;

    @Schema(description = "文本输入高宽")
    private TemplateWHDTOV2 textScaleWH;

    @Schema(description = "模版高宽")
    private TemplateWHDTOV2 tempWH;

    @Schema(description = "小票背景")
    private String background;

    @Schema(description = "纸张模版选择")
    private String pageSelected;

    @Schema(description = "模版选择")
    private String tempSelected;

    @Schema(description = "logo高度")
    private Integer logTop;

    @Schema(description = "二维码高度")
    private BigDecimal qrTop;

    @Schema(description = "文本高度")
    private Integer textTop;

    @Schema(description = "模板图片地址")
    private String imgList;

    @Schema(description = "描述集合")
    private String descList;
}
