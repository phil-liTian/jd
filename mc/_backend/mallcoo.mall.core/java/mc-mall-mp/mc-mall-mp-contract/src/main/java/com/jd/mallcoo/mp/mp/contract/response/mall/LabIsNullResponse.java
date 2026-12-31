package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 标签检查响应
 * 对应 .NET: labIsNull
 *
 * @author mallcoo
 */
@Data
@Schema(description = "标签检查响应")
public class LabIsNullResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Msg")
    @Schema(description = "消息")
    private String msg;

    @JsonProperty("Data")
    @Schema(description = "数据")
    private Object data;

    @JsonProperty("Code")
    @Schema(description = "代码")
    private Integer code;
}
