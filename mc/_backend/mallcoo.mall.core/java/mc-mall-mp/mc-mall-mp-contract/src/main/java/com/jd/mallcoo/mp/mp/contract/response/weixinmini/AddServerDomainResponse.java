package com.jd.mallcoo.mp.mp.contract.response.weixinmini;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 添加服务器域名响应
 */
@Data
@Schema(description = "添加服务器域名响应")
public class AddServerDomainResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("Message")
    @Schema(description = "结果消息")
    private String message;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("DomainCount")
    @Schema(description = "添加的域名数量")
    private Integer domainCount;

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;
}
