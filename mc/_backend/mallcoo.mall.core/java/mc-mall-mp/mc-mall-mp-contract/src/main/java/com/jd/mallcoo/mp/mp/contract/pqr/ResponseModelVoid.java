package com.jd.mallcoo.mp.mp.contract.pqr;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 响应模型（无数据）
 */
@Data
@Schema(description = "响应模型（无数据）")
public class ResponseModelVoid {

    /**
     * 状态码，默认为成功(1)
     */
    @JsonProperty("m")
    @Schema(description = "状态码")
    private int code = 1;

    /**
     * 消息
     */
    @JsonProperty("e")
    @Schema(description = "消息")
    private String message;

    public ResponseModelVoid() {
        this.code = 1;
    }
}
