package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.page.AppTemplateItemDto;
import com.jd.mallcoo.mp.mp.contract.dto.page.CustomPageItemDto;
import com.jd.mallcoo.mp.mp.contract.dto.page.DraftItemDto;
import com.jd.mallcoo.mp.mp.contract.dto.page.RowTemplateDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 页面编辑响应DTO
 * 对应.NET PageController.PageEdit返回的ViewBag数据
 * 同时对齐 page-edit-init.ts 中 PageEditInitData 的 mock 结构
 */
@Data
@Schema(description = "页面编辑响应")
public class PageEditResponse {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    @Schema(description = "平台类型")
    @JsonProperty("PlatForm")
    private Integer platForm;

    @Schema(description = "页面类型")
    @JsonProperty("PageType")
    private Integer pageType;

    @Schema(description = "草稿ID")
    @JsonProperty("DraftID")
    private Long draftID;

    @Schema(description = "草稿列表")
    @JsonProperty("DraftList")
    private List<DraftItemDto> draftList;

    @Schema(description = "线上模型JSON（新建时，对齐 C# ViewBag.OnlineModel → #OnlineModel）")
    @JsonProperty("OnlineModel")
    private String onlineModel;

    @Schema(description = "草稿模型JSON（编辑时，对齐 C# ViewBag.DraftModel → #DraftModel）")
    @JsonProperty("DraftModel")
    private String draftModel;

    @Schema(description = "应用模板列表（完整 AppTemplete 结构，含 RowConfig）")
    @JsonProperty("AppTempleteList")
    private List<AppTemplateItemDto> appTempleteList;

    @Schema(description = "自定义组件列表")
    @JsonProperty("CustomPageItems")
    private List<CustomPageItemDto> customPageItems;

    @Schema(description = "Row组件模板")
    @JsonProperty("RowTemplates")
    private List<RowTemplateDto> rowTemplates;

    @Schema(description = "是否是AppID设置页面")
    @JsonProperty("IsAppIdSetting")
    private Boolean isAppIdSetting;

    @Schema(description = "是否新版本页面")
    @JsonProperty("IsNewEdition")
    private Boolean isNewEdition;

    @Schema(description = "应用ID")
    @JsonProperty("AppId")
    private String appId;

    @Schema(description = "页面JSON配置")
    @JsonProperty("PageJsonSettings")
    private String pageJsonSettings;

    @Schema(description = "编辑Action名称")
    @JsonProperty("EditAction")
    private String editAction;

    // ===== 以下字段对齐 page-edit-init.ts PageEditInitData mock =====

    @Schema(description = "新模板数据JSON（pageedit.js 读取 #NewDataListJson）")
    @JsonProperty("NewDataListJson")
    private String newDataListJson;

    @Schema(description = "模板配置JSON（TemplateData.init 读取 #TemplateDataJson）")
    @JsonProperty("TemplateDataJson")
    private String templateDataJson;

    @Schema(description = "活动类型字典")
    @JsonProperty("ActivityTypeDict")
    private Map<String, Object> activityTypeDict;

    @Schema(description = "个人中心站点域名")
    @JsonProperty("UcSiteDomain")
    private String ucSiteDomain;

    @Schema(description = "是否可发布（#btnPub 显示依据）")
    @JsonProperty("IsCanPublish")
    private Boolean isCanPublish;

    @Schema(description = "草稿配置数量（pageedit.js initEdit 用 #HasSetting>0 判断显示列表）")
    @JsonProperty("DraftCount")
    private Integer draftCount;
}
