package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信素材模态框请求DTO
 */
@Data
@Schema(description = "微信素材模态框请求")
public class WeixinMaterialModalRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "素材类型", example = "image")
    private String type;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "关键字")
    private String keyword = "";

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
