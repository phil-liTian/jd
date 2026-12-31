package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取标签模型响应
 * 对应 .NET: GetLableModel
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取标签模型响应")
public class GetLableModelResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Data")
    @Schema(description = "数据")
    private Object data;

    @JsonProperty("Msg")
    @Schema(description = "消息")
    private String msg;
}
