package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面编辑请求DTO
 * 对应 pageEdit 方法参数
 */
@Data
@Schema(description = "页面编辑请求")
public class PageEditRequest {

    @JsonProperty("ID")
    @Schema(description = "草稿ID", example = "12345")
    private Long id;

    @JsonProperty("PlatForm")
    @Schema(description = "平台类型", example = "1", required = true)
    private Integer platForm;

    @JsonProperty("PageType")
    @Schema(description = "页面类型", example = "1", required = true)
    private Integer pageType;

    @JsonProperty("AppId")
    @Schema(description = "应用ID", example = "weixin")
    private String appId;

    @JsonProperty("MallId")
    private Long mallId;
}
