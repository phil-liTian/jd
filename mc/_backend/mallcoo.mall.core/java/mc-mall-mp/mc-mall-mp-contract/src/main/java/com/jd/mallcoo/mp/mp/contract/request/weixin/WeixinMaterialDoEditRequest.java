package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存微信素材请求DTO
 */
@Data
@Schema(description = "保存微信素材请求")
public class WeixinMaterialDoEditRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "素材类型", example = "image")
    private String type;

    @Schema(description = "素材ID")
    private Long id;

    @Schema(description = "标题")
    private String title;

    @Schema(description = "素材源地址")
    private String sourceUrl;
}
