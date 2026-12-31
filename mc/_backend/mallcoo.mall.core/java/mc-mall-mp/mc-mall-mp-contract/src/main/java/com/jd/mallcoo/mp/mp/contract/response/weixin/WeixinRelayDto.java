package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信转发DTO
 */
@Data
@Schema(description = "微信转发")
public class WeixinRelayDto {

    @Schema(description = "标题")
    private String title;

    @Schema(description = "描述")
    private String description;

    @Schema(description = "图片URL")
    private String picUrl;

    @Schema(description = "链接")
    private String link;
}
