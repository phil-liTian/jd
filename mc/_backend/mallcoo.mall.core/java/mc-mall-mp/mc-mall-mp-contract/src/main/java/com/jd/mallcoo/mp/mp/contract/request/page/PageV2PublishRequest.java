package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面V2发布请求DTO
 */
@Data
@Schema(description = "页面V2发布请求")
public class PageV2PublishRequest {

    @JsonProperty("PageID")
    @Schema(description = "页面ID", required = true)
    private Long pageId;

    @JsonProperty("MallID")
    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @JsonProperty("HtmlListData")
    @Schema(description = "HTML数据")
    private String htmlListData;

    @JsonProperty("PublishApplication")
    @Schema(description = "确认发布的发布应用")
    private List<String> publishApplication;

    @JsonProperty("PageType")
    @Schema(description = "发布选择的页面类型")
    private Integer pageType;
}