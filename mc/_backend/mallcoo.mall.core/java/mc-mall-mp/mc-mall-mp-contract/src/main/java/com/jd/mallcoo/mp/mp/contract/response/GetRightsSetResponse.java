package com.jd.mallcoo.mp.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.activity.RightsSetParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取权益设置响应
 */
@Data
public class GetRightsSetResponse {

    @JsonProperty("m")
    @Schema(description = "状态码")
    private Integer code;

    @JsonProperty("d")
    @Schema(description = "数据")
    private List<RightsSetParam> data;

    @JsonProperty("e")
    @Schema(description = "消息")
    private String message;

    public GetRightsSetResponse() {
        this.code = 1; // 默认为成功
    }
}
