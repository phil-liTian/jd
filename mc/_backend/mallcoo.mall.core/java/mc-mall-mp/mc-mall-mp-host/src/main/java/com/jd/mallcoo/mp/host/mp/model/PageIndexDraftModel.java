package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 首页列表页Model
 */
@Data
@Schema(description = "首页草稿模型")
public class PageIndexDraftModel {

    /**
     * 页面ID
     */
    @JsonProperty("ID")
    @Schema(description = "页面ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 配置应用于哪个平台
     */
    @JsonProperty("PlatForm")
    @Schema(description = "配置应用于哪个平台")
    private Integer platForm;

    /**
     * 页面类型：首页、个人中心
     */
    @JsonProperty("PageType")
    @Schema(description = "页面类型：首页、个人中心")
    private Integer pageType;

    /**
     * 页面配置名称
     */
    @JsonProperty("PageSettingName")
    @Schema(description = "页面配置名称")
    private String pageSettingName;

    /**
     * 用于标记草稿
     */
    @JsonProperty("IsActive")
    @Schema(description = "用于标记草稿")
    private Boolean isActive;

    /**
     * 发布状态：0未发布，1已发布
     */
    @JsonProperty("PublishState")
    @Schema(description = "发布状态：0未发布，1已发布")
    private Integer publishState;

    /**
     * 描述
     */
    @JsonProperty("PageDesc")
    @Schema(description = "描述")
    private String pageDesc;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    /**
     * 创建人
     */
    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    /**
     * 修改人
     */
    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    /**
     * 版本【新增的都使用2.0版本】
     */
    @JsonProperty("Verson")
    @Schema(description = "版本【新增的都使用2.0版本】")
    private Integer verson;

    /**
     * 应用到已发布的数据
     */
    @JsonProperty("ApplyTo_Publish")
    @Schema(description = "应用到已发布的数据")
    private List<String> applyTo_Publish;

    /**
     * 应用到未发布的数据
     */
    @JsonProperty("ApplyTo_NotPublish")
    @Schema(description = "应用到未发布的数据")
    private List<String> applyTo_NotPublish;

    /**
     * 是否包含H5
     */
    @JsonProperty("IsContainsH5")
    @Schema(description = "是否包含H5")
    private Integer isContainsH5;

    /**
     * 应用到的【首页、小程序等等】
     */
    @JsonProperty("PageApplyPlatformList")
    @Schema(description = "应用到的【首页、小程序等等】")
    private List<Object> pageApplyPlatformList;
}
