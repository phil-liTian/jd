package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 发布入参
 */
@Data
@Schema(description = "发布参数")
public class PublishParam {

    /**
     * 页面ID
     */
    @JsonProperty("PageID")
    @Schema(description = "页面ID")
    private Long pageID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * HTML数据
     */
    @JsonProperty("HtmlListData")
    @Schema(description = "HTML数据")
    private String htmlListData;

    /**
     * 确认发布的发布应用
     */
    @JsonProperty("PublishApplication")
    @Schema(description = "确认发布的发布应用")
    private List<String> publishApplication;

    /**
     * 发布选择的页面类型
     */
    @JsonProperty("PageType")
    @Schema(description = "发布选择的页面类型")
    private Integer pageType;
}
