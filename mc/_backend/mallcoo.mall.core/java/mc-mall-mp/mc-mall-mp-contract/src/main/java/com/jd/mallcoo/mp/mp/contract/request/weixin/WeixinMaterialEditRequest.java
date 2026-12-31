package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑微信素材请求DTO
 */
@Data
@Schema(description = "编辑微信素材请求")
public class WeixinMaterialEditRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "素材类型", example = "image")
    private String type;

    @Schema(description = "素材ID")
    private Long id;

    @Schema(description = "是否来自菜单编辑")
    private Boolean isFromMenuEdit;

    @Schema(description = "是否返回")
    private Boolean isBack = false;
}
