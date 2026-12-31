package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 页面设置入参
 */
@Data
@Schema(description = "页面设置参数")
public class PageSettingParam {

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
     * 页面标题
     */
    @JsonProperty("PageName")
    @Schema(description = "页面标题")
    private String pageName;

    /**
     * 页面备注
     */
    @JsonProperty("PageDesc")
    @Schema(description = "页面备注")
    private String pageDesc;

    /**
     * 发布的页面
     */
    @JsonProperty("PageType")
    @Schema(description = "发布的页面")
    private Integer pageType;

    /**
     * 绑定的应用数据
     */
    @JsonProperty("BindingApplication")
    @Schema(description = "绑定的应用数据")
    private List<String> bindingApplication;
}
