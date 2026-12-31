package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面V2保存请求DTO
 * 对应C#: PageEditModel
 */
@Data
@Schema(description = "页面V2保存请求")
public class PageV2SaveRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "页面数据JSON", required = true)
    private String pageData;

    @Schema(description = "页面组件列表JSON")
    private String strPageItemList;

    @Schema(description = "资源列表JSON")
    private String resListData;

    @Schema(description = "行资源列表JSON")
    private String rowResListData;

    @Schema(description = "底部菜单资源列表JSON")
    private String bottomResListData;

    @Schema(description = "用户信息资源列表JSON")
    private String userInfoResListData;

    @Schema(description = "HTML列表数据")
    private String htmlListData;

    @Schema(description = "是否发布 0否 1是")
    private Integer isPublish;

    @Schema(description = "是否校验 0否 1是")
    private Integer isValidate;

    @Schema(description = "备注")
    private String remark;

    @Schema(description = "应用ID")
    private String appId;

    @Schema(description = "页面草稿ID")
    private Long page_Id;

    @Schema(description = "浮标系统功能JSON")
    private String buoysysfun;

    @Schema(description = "草稿浮标ID")
    private Long draftBuoyId;
}
