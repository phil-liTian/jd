package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.page.AppletViewModel;
import com.jd.mallcoo.mp.mp.contract.dto.page.AppTemplateListItemDto;
import com.jd.mallcoo.mp.mp.contract.dto.page.CustomPageItemListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面编辑响应DTO (PageV2版本)
 * 对应.NET PageV2Controller.PageEdit返回的ViewBag数据
 */
@Data
@Schema(description = "页面编辑响应")
public class PageV2EditResponse {

    @JsonProperty("ID")
    @Schema(description = "页面配置ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("PlatForm")
    @Schema(description = "平台类型")
    private Integer platForm;

    @JsonProperty("PlatFormDesc")
    @Schema(description = "平台类型描述")
    private String platFormDesc;

    @JsonProperty("PageType")
    @Schema(description = "页面类型")
    private Integer pageType;

    @JsonProperty("PageTypeDesc")
    @Schema(description = "页面类型描述")
    private String pageTypeDesc;

    @JsonProperty("EditAction")
    @Schema(description = "编辑Action")
    private String editAction;

    @JsonProperty("DraftModel")
    @Schema(description = "草稿模型JSON")
    private String draftModel;

    @JsonProperty("IsShowSavePublishBtn")
    @Schema(description = "是否显示保存发布按钮")
    private Integer isShowSavePublishBtn;

    @JsonProperty("IsCanPublish")
    @Schema(description = "是否可以发布")
    private String isCanPublish;

    @JsonProperty("ApplyList")
    @Schema(description = "应用列表")
    private List<AppletViewModel> applyList;

    @JsonProperty("NewDataListJson")
    @Schema(description = "模板数据JSON")
    private String newDataListJson;

    @JsonProperty("TemplateDataJson")
    @Schema(description = "模板配置JSON")
    private String templateDataJson;

    @JsonProperty("AppTempleteList")
    @Schema(description = "应用模板列表")
    private List<AppTemplateListItemDto> appTempleteList;

    @JsonProperty("AppTempleteListJson")
    @Schema(description = "应用模板列表JSON")
    private String appTempleteListJson;

    @JsonProperty("SrcCustomList")
    @Schema(description = "自定义组件源")
    private List<CustomPageItemListItemDto> srcCustomList;

    @JsonProperty("IsNewEdition")
    @Schema(description = "是否是新版本页面")
    private Boolean isNewEdition;

    @JsonProperty("DraftBuoyId")
    @Schema(description = "浮标系统功能资源ID（默认0，编辑模式从草稿浮标取）")
    private Long draftBuoyId;
}
