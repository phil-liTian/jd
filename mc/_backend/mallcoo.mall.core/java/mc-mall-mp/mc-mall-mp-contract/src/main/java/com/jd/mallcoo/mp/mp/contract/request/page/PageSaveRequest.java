package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面保存请求DTO
 * 对应 pageDoEdit 方法参数
 */
@Data
@Schema(description = "页面保存请求")
public class PageSaveRequest {

    @JsonProperty("PageData")
    @Schema(description = "页面数据JSON", required = true)
    private String pageData;

    @JsonProperty("StrPageItemList")
    @Schema(description = "页面组件列表JSON", required = true)
    private String strPageItemList;

    @JsonProperty("ResListData")
    @Schema(description = "资源列表数据JSON", required = true)
    private String resListData;

    @JsonProperty("RowResListData")
    @Schema(description = "行资源列表数据JSON", required = true)
    private String rowResListData;

    @JsonProperty("BottomResListData")
    @Schema(description = "底部资源列表数据JSON")
    private String bottomResListData;

    @JsonProperty("UserInfoResListData")
    @Schema(description = "用户信息资源列表数据JSON")
    private String userInfoResListData;

    @JsonProperty("HtmlListData")
    @Schema(description = "HTML列表数据JSON")
    private String htmlListData;

    @JsonProperty("IsPublish")
    @Schema(description = "是否发布", example = "0")
    private Integer isPublish;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("IsValidate")
    @Schema(description = "仅验证不保存", example = "0")
    private Integer isValidate;

    @JsonProperty("AppId")
    @Schema(description = "应用ID", example = "weixin")
    private String appId;

    /**
     * 商场ID
     * 注意：本接口走 @ModelAttribute 表单绑定（前端 pageedit.js 发 mallID=...），
     * @JsonProperty 对表单绑定无效，属性名必须与前端字段名一致才能命中。
     * 故字段命名 mallID（对齐 PagePublishRequest）。
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
