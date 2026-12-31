package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "验证码")
public class GetVCodeRequest {

    @Schema(description = "类型 - 短信：1,图形：2,滑动：3")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "场景：注册，登录，找回密码等等")
    @JsonProperty("Scene")
    private Integer scene;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "手机号(图形验证不需要可省略)")
    @JsonProperty("Keyword")
    private String keyword;

    @Schema(description = "短信验证码内容，需要包含{0}占位符号")
    @JsonProperty("Content")
    private String content;

    @Schema(description = "图片验证码宽度，可省略")
    @JsonProperty("Width")
    private Integer width = 80;

    @Schema(description = "图片验证码高度，可省略")
    @JsonProperty("Height")
    private Integer height = 30;

}
