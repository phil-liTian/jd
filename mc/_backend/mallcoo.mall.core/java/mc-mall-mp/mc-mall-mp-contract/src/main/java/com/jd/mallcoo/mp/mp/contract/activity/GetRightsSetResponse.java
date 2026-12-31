package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 获取权益设置响应
 * 
 * @param <T> 数据类型
 */
@Data
@Schema(description = "获取权益设置响应")
public class GetRightsSetResponse<T> {

    /**
     * 状态码
     */
    @JsonProperty("Code")
    @Schema(description = "状态码")
    private int code;

    /**
     * 数据
     */
    @JsonProperty("Data")
    @Schema(description = "数据")
    private T data;

    /**
     * 消息
     */
    @JsonProperty("Message")
    @Schema(description = "消息")
    private String message;
}
