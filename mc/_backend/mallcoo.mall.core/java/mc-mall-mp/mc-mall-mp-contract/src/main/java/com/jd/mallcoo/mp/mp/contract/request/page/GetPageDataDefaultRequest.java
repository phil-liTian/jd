package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取页面默认数据请求DTO
 * 对应 getPageDataDefault 方法参数
 */
@Data
@Schema(description = "获取页面默认数据请求")
public class GetPageDataDefaultRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @JsonProperty("PlatForm")
    @Schema(description = "平台类型", required = true)
    private Integer platForm;

    @JsonProperty("PageType")
    @Schema(description = "页面类型", required = true)
    private Integer pageType;
}
