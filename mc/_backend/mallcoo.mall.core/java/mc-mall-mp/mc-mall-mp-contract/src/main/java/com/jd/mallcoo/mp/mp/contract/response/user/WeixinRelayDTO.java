package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享DTO
 */
@Data
@Schema(description = "微信分享")
public class WeixinRelayDTO {

    @JsonProperty("Photo")
    @Schema(description = "分享图片")
    private String photo;

    @JsonProperty("Title")
    @Schema(description = "转发标题")
    private String title;

    @JsonProperty("Content")
    @Schema(description = "转发内容")
    private String content;
}