package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 页面草稿列表项DTO
 * 对齐 /api/mp/PageV2/PageListView 返回结构及 page-edit-init.ts mock
 */
@Data
@Schema(description = "页面草稿列表项")
public class PageDraftListItemDto {

    @Schema(description = "草稿ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "AppId")
    @JsonProperty("AppId")
    private String appId;

    @Schema(description = "平台类型")
    @JsonProperty("PlatForm")
    private Integer platForm;

    @Schema(description = "平台类型描述（前端njk计算）")
    @JsonProperty("PlatFormDesc")
    private String platFormDesc;

    @Schema(description = "页面类型")
    @JsonProperty("PageType")
    private Integer pageType;

    @Schema(description = "页面类型描述（前端njk计算）")
    @JsonProperty("PageTypeDesc")
    private String pageTypeDesc;

    @Schema(description = "配置名称")
    @JsonProperty("PageSettingName")
    private String pageSettingName;

    @Schema(description = "页面描述")
    @JsonProperty("PageDesc")
    private String pageDesc;

    @Schema(description = "是否活跃")
    @JsonProperty("IsActive")
    private Boolean isActive;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "状态描述（前端njk计算）")
    @JsonProperty("StatusDesc")
    private String statusDesc;

    @Schema(description = "版本号")
    @JsonProperty("Verson")
    private Integer verson;

    @Schema(description = "发布状态")
    @JsonProperty("PublishState")
    private Integer publishState;

    @Schema(description = "发布状态描述（前端njk计算）")
    @JsonProperty("PublishStateDesc")
    private String publishStateDesc;

    @Schema(description = "是否包含H5")
    @JsonProperty("IsContainsH5")
    private Integer isContainsH5;

    @Schema(description = "应用到的平台列表")
    @JsonProperty("PageApplyPlatformList")
    private List<PageApplyPlatformDto> pageApplyPlatformList;

    @Schema(description = "已发布应用（前端njk计算）")
    @JsonProperty("ApplyToPublish")
    private List<String> applyToPublish;

    @Schema(description = "未发布应用（前端njk计算）")
    @JsonProperty("ApplyToNotPublish")
    private List<String> applyToNotPublish;

    @Schema(description = "是否存在PageJson草稿")
    @JsonProperty("HasJsonDraft")
    private Boolean hasJsonDraft;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "更新时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "更新人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "备注")
    @JsonProperty("Remark")
    private String remark;
}
