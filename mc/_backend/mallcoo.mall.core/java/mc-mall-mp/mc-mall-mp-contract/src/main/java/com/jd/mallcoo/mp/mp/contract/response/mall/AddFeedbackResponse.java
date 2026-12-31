package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 添加反馈响应DTO
 * 对应 .NET MallController.AddFeedback 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "添加反馈响应")
public class AddFeedbackResponse {

    @JsonProperty("Code")
    @Schema(description = "响应码")
    private Integer code;

    @JsonProperty("Msg")
    @Schema(description = "响应消息")
    private String msg;
}
