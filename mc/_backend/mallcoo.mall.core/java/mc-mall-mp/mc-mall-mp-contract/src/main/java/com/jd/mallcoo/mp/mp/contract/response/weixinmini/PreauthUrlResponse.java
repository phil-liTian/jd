package com.jd.mallcoo.mp.mp.contract.response.weixinmini;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取预授权URL响应
 */
@Data
@Schema(description = "获取预授权URL响应")
public class PreauthUrlResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("Url")
    @Schema(description = "预授权URL")
    private String url;

    @JsonProperty("Message")
    @Schema(description = "结果消息")
    private String message;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;
}
