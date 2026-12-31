package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 通用API结果
 * @param <T> 数据类型
 */
@Data
@Schema(description = "通用API结果")
public class ApiResult<T> {

    @JsonProperty("Data")
    @Schema(description = "数据")
    private T data;

    @JsonProperty("Code")
    @Schema(description = "状态码")
    private Integer code;

    @JsonProperty("Message")
    @Schema(description = "消息")
    private String message;

    @Schema(description = "异常信息")
    private Exception exception;
}
