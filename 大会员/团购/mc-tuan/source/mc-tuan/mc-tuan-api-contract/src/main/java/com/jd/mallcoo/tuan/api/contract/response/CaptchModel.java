package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CaptchModel {

    @Schema(description = "图形验证码")
    @JsonProperty("Captch")
    private String captch;

    @Schema(description = "图形验证码Key")
    @JsonProperty("CaptchKey")
    private String captchKey;
}
