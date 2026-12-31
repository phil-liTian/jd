package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "验证营销活动限制请求")
public class CheckActivityLimitRequest {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "用户ID")
    @JsonProperty("UserID")
    private Long userId;

    @Schema(description = "团购ID")
    @JsonProperty("TuanID")
    private Long tuanId;

}
