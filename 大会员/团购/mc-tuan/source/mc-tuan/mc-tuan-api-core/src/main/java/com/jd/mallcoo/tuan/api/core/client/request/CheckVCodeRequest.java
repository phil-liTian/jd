package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.MobileType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CheckVCodeRequest {
    @Schema(description = "类型 - 短信：1,图形：2,滑动：3")
    @JsonProperty("Type")
    private int type;

    @Schema(description = "场景：注册，登录，找回密码等等")
    @JsonProperty("Scene")
    private MobileType scene;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "手机号或其他ID")
    @JsonProperty("Keyword")
    private String keyword;

    @Schema(description = "验证码")
    @JsonProperty("VCode")
    private String vCode;
}
