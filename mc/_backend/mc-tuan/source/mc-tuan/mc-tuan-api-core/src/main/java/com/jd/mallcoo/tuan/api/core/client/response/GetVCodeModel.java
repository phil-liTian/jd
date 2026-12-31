package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "获取验证码")
public class GetVCodeModel {

    @Schema(description = "图片")
    @JsonProperty("Image")
    private String image;

    @Schema(description = "图形验证码时生成的GUID")
    @JsonProperty("Keyword")
    private String keyword;

}
