package com.jd.mallcoo.cardvoucher.taskservice.email.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 返回结果
 *
 * @param <T> 数据类型
 */
@Data
@Schema(description = "邮件响应基础类")
public class EmailResponseBase<T> {

    @JsonProperty("m")
    @Schema(description = "状态码")
    private Integer code;

    @JsonProperty("e")
    @Schema(description = "消息")
    private String message;

    @JsonProperty("d")
    @Schema(description = "数据")
    private T data;
}
