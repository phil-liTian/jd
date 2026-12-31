package com.jd.mallcoo.tuan.service.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 用户请求基类
 */
@Data
public class UserRequestBase {

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 用户Id
     */
    @JsonProperty("UserId")
    @Schema(description = "用户Id")
    private Long userId;
}
