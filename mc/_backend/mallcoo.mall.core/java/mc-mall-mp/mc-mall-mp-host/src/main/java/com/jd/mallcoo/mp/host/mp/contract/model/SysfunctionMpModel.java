package com.jd.mallcoo.mp.host.mp.contract.model;

import com.jd.mallcoo.mp.pojo.entity.SysfunctionResMiniprogram;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 系统功能MP模型
 * 对应 .NET: SysfunctionMpModel
 */
@Data
@Schema(description = "系统功能MP模型")
public class SysfunctionMpModel implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "系统功能资源ID")
    private String id;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "系统功能的内容类型：自定义链接或系统功能sysfunc")
    private Integer cmsType;

    @Schema(description = "自定义链接")
    private String url;

    @Schema(description = "最终所选的系统功能类型")
    private Integer optionType;

    @Schema(description = "系统功能类型名称")
    private String optionTypeName;

    @Schema(description = "一级选项")
    private Integer optionLevel1;

    @Schema(description = "一级选项名称")
    private String optionLevel1Name;

    @Schema(description = "二级选项")
    private Integer optionLevel2;

    @Schema(description = "二级选项名称")
    private String optionLevel2Name;

    @Schema(description = "自定义分类ID(一级)")
    private Long categoryID;

    @Schema(description = "自定义分类ID(二级)")
    private Long subCategoryID;

    @Schema(description = "详情ID")
    private Long refID;

    @Schema(description = "详情名称")
    private String refName;

    @Schema(description = "系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分")
    private Integer jsEvent;

    @Schema(description = "小程序，仅当CmsType==Miniprogram时有效")
    private SysfunctionResMiniprogram miniprogram;
}
