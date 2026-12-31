package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享配置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "微信分享配置")
public class WeixinRelayDto {

    @JsonProperty("Title")
    @Schema(description = "分享标题")
    private String title;

    @JsonProperty("Content")
    @Schema(description = "分享描述")
    private String desc;

    @JsonProperty("Link")
    @Schema(description = "分享链接")
    private String link;

    @JsonProperty("Photo")
    @Schema(description = "分享图片URL")
    private String imgUrl;

    @JsonProperty("IsEnable")
    @Schema(description = "是否启用")
    private Boolean isEnable;
}
