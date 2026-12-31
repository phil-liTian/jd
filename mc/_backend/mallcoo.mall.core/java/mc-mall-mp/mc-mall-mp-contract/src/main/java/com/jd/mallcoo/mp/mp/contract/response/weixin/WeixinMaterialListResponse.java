package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 微信素材列表响应DTO
 */
@Data
@Schema(description = "微信素材列表响应")
public class WeixinMaterialListResponse {

    @Schema(description = "素材列表")
    private List<WeixinMaterialDto> list;

    @Schema(description = "总数")
    private Long count;

    @Schema(description = "关键字")
    private String keyword;

    @Schema(description = "分页信息")
    private String pager;
}
