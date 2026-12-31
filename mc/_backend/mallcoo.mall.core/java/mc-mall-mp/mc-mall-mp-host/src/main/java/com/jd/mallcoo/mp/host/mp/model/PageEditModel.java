package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面编辑模型
 */
@Data
@Schema(description = "页面编辑模型")
public class PageEditModel {

    @JsonProperty("PageData")
    @Schema(description = "页面数据")
    private String pageData;

    @JsonProperty("StrPageItemList")
    @Schema(description = "页面项列表")
    private String strPageItemList;

    @JsonProperty("ResListData")
    @Schema(description = "资源列表数据")
    private String resListData;

    @JsonProperty("RowResListData")
    @Schema(description = "行资源列表数据")
    private String rowResListData;

    @JsonProperty("BottomResListData")
    @Schema(description = "底部资源列表数据")
    private String bottomResListData;

    @JsonProperty("UserInfoResListData")
    @Schema(description = "用户信息资源列表数据")
    private String userInfoResListData;

    @JsonProperty("HtmlListData")
    @Schema(description = "HTML列表数据")
    private String htmlListData;

    @JsonProperty("IsPublish")
    @Schema(description = "是否发布")
    private Integer isPublish;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("IsValidate")
    @Schema(description = "是否验证")
    private Integer isValidate;

    @JsonProperty("AppId")
    @Schema(description = "应用ID")
    private String appId;

    @JsonProperty("Page_Id")
    @Schema(description = "页面ID")
    private Long page_Id;

    @JsonProperty("Buoysysfun")
    @Schema(description = "浮标系统功能")
    private String buoysysfun;
}
