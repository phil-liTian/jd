package com.jd.mallcoo.mp.mp.contract.response.weixin;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 微信图文DTO
 */
@Data
@Schema(description = "微信图文")
public class WeixinArticleDto {

    @Schema(description = "关联表ID")
    @JsonProperty("RefID")
    private Long refID;

    @Schema(description = "目标页类型")
    @JsonProperty("TargetPageType")
    private Integer targetPageType;

    @Schema(description = "活动类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "一级分类ID")
    @JsonProperty("CategoryID")
    private Long categoryID;

    @Schema(description = "二级分类ID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    @Schema(description = "缩略图")
    @JsonProperty("Thumb")
    private String thumb;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "内容")
    @JsonProperty("Content")
    private String content;

    @Schema(description = "微信素材ID")
    @JsonProperty("MpArticleID")
    private String mpArticleID;

    @Schema(description = "微信地址")
    @JsonProperty("MpArticleUrl")
    private String mpArticleUrl;

    @Schema(description = "摘要")
    @JsonProperty("Abstract")
    private String abstracts;

    @Schema(description = "标题")
    @JsonProperty("Title")
    private String title;

    @Schema(description = "描述")
    @JsonProperty("Description")
    private String description;

    @Schema(description = "图片地址")
    @JsonProperty("PicUrl")
    private String picUrl;

    @Schema(description = "跳转URL")
    @JsonProperty("Url")
    private String url;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "创建人ID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "更新时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "更新人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "更新人")
    @JsonProperty("Updator")
    private String updator;
}
