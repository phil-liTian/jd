package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 页面设置展示实体
 */
@Data
@Schema(description = "页面设置展示实体")
public class PageSettingModel {

    /**
     * 页面ID
     */
    @JsonProperty("PageID")
    @Schema(description = "页面ID")
    private Long pageID;

    /**
     * 页面名称
     */
    @JsonProperty("PageName")
    @Schema(description = "页面名称")
    private String pageName;

    /**
     * 页面描述
     */
    @JsonProperty("PageDesc")
    @Schema(description = "页面描述")
    private String pageDesc;

    /**
     * 页面类型
     */
    @JsonProperty("PageType")
    @Schema(description = "页面类型")
    private Integer pageType;

    /**
     * 绑定页面的key值集合
     */
    @JsonProperty("ApplyKeyList")
    @Schema(description = "绑定页面的key值集合")
    private List<String> applyKeyList;

    /**
     * 已经绑定得数据
     */
    @JsonProperty("BindingKeyList")
    @Schema(description = "已经绑定得数据")
    private List<String> bindingKeyList;
}
