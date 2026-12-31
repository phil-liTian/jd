package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 使用系统功能
 */
@Data
@Schema(description = "使用系统功能")
public class UseSysFucntionVM {

    /**
     * 系统功能的内容类型：自定义链接或系统功能sysfunc
     * <p>枚举类型: CmsType</p>
     */
    @JsonProperty("CmsType")
    @Schema(description = "系统功能的内容类型：自定义链接或系统功能sysfunc")
    private Integer cmsType;

    /**
     * 自定义链接
     */
    @JsonProperty("Url")
    @Schema(description = "自定义链接")
    private String url;

    /**
     * 最终所选的系统功能类型
     * <p>枚举类型: SysfuncOptionType</p>
     */
    @JsonProperty("OptionType")
    @Schema(description = "最终所选的系统功能类型")
    private Integer optionType;

    /**
     * 一级选项
     * <p>枚举类型: MSysfunctionList</p>
     */
    @JsonProperty("OptionLevel1")
    @Schema(description = "一级选项")
    private Integer optionLevel1;

    /**
     * 二级选项
     * <p>枚举类型: MSysfunctionList</p>
     */
    @JsonProperty("OptionLevel2")
    @Schema(description = "二级选项")
    private Integer optionLevel2;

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
     * 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
     * <p>枚举类型: MJsEvent</p>
     */
    @JsonProperty("JsEvent")
    @Schema(description = "系统功能类型(Type)为js事件时的具体事件")
    private Integer jsEvent;
}
