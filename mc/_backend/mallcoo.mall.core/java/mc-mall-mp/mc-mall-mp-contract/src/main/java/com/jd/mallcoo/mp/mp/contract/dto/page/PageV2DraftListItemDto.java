package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 页面草稿列表项DTO (PageV2版本)
 */
@Data
@Schema(description = "页面草稿列表项")
public class PageV2DraftListItemDto {

    @JsonProperty("ID")
    @Schema(description = "草稿ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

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

    @JsonProperty("PageSettingName")
    @Schema(description = "配置名称")
    private String pageSettingName;

    @JsonProperty("PageDesc")
    @Schema(description = "页面描述")
    private String pageDesc;

    @JsonProperty("IsActive")
    @Schema(description = "是否活跃")
    private Boolean isActive;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

    @JsonProperty("Verson")
    @Schema(description = "版本号")
    private Integer verson;

    @JsonProperty("PublishState")
    @Schema(description = "发布状态")
    private Integer publishState;

    @JsonProperty("PublishStateDesc")
    @Schema(description = "发布状态描述")
    private String publishStateDesc;

    @JsonProperty("IsContainsH5")
    @Schema(description = "是否包含H5")
    private Integer isContainsH5;

    @JsonProperty("PageApplyPlatformList")
    @Schema(description = "应用到平台列表")
    private List<PageApplyPlatformDto> pageApplyPlatformList;

    @JsonProperty("ApplyToPublish")
    @Schema(description = "已发布应用")
    private List<String> applyToPublish;

    @JsonProperty("ApplyToNotPublish")
    @Schema(description = "未发布应用")
    private List<String> applyToNotPublish;

    @JsonProperty("HasJsonDraft")
    @Schema(description = "是否存在PageJson草稿（用于展示复制地址）")
    private Boolean hasJsonDraft;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;
}
