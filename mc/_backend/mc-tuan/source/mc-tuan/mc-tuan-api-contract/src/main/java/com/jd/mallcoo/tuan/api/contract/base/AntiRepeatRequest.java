package com.jd.mallcoo.tuan.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "防重复提交请求基类")
public class AntiRepeatRequest extends UserRequestBase {

    @Schema(description = "防重复提交标识")
    @JsonProperty("_R")
    private String r;

}
