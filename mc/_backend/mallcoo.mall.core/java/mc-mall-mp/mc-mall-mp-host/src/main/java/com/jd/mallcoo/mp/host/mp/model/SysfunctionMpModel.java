package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 系统功能MP模型
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Model.DTO.SysfunctionMpModel
 */
@Data
@Schema(description = "系统功能MP模型")
public class SysfunctionMpModel {

    /**
     * 系统功能资源ID
     */
    @JsonProperty("ID")
    @Schema(description = "系统功能资源ID")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 系统功能的内容类型：自定义链接或系统功能sysfunc
     */
    @JsonProperty("CmsType")
    @Schema(description = "系统功能的内容类型")
    private Integer cmsType;

    /**
     * 自定义链接
     */
    @JsonProperty("Url")
    @Schema(description = "自定义链接")
    private String url;

    /**
     * 最终所选的系统功能类型
     */
    @JsonProperty("OptionType")
    @Schema(description = "最终所选的系统功能类型")
    private Integer optionType;

    /**
     * 系统功能类型名称
     */
    @JsonProperty("OptionTypeName")
    @Schema(description = "系统功能类型名称")
    private String optionTypeName;

    /**
     * 一级选项
     */
    @JsonProperty("OptionLevel1")
    @Schema(description = "一级选项")
    private Integer optionLevel1;

    /**
     * 一级选项名称
     */
    @JsonProperty("OptionLevel1Name")
    @Schema(description = "一级选项名称")
    private String optionLevel1Name;

    /**
     * 二级选项
     */
    @JsonProperty("OptionLevel2")
    @Schema(description = "二级选项")
    private Integer optionLevel2;

    /**
     * 二级选项名称
     */
    @JsonProperty("OptionLevel2Name")
    @Schema(description = "二级选项名称")
    private String optionLevel2Name;

    /**
     * 自定义分类ID(一级)
     */
    @JsonProperty("CategoryID")
    @Schema(description = "自定义分类ID(一级)")
    private Long categoryID;

    /**
     * 自定义分类ID(二级)
     */
    @JsonProperty("SubCategoryID")
    @Schema(description = "自定义分类ID(二级)")
    private Long subCategoryID;

    /**
     * 详情ID
     */
    @JsonProperty("RefID")
    @Schema(description = "详情ID")
    private Long refID;

    /**
     * 详情名称
     */
    @JsonProperty("RefName")
    @Schema(description = "详情名称")
    private String refName;

    /**
     * 系统功能类型(Type)为js事件时的具体事件
     */
    @JsonProperty("JsEvent")
    @Schema(description = "JS事件")
    private Integer jsEvent;

    /**
     * 小程序信息
     */
    @JsonProperty("Miniprogram")
    @Schema(description = "小程序信息")
    private Object miniprogram;
}
