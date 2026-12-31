package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 文章分类DTO
 * 对应 .NET: Mc.Mall.Entity.Content.ArticleCategory
 */
@Data
@Schema(description = "文章分类")
public class ArticleCategoryDTO {

    @Schema(description = "主键ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "分类标题")
    @JsonProperty("Title")
    private String title;

    @Schema(description = "分类副标题")
    @JsonProperty("SubTitle")
    private String subTitle;

    @Schema(description = "分类图片")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "是否隐藏")
    @JsonProperty("IsHide")
    private Boolean isHide;

    @Schema(description = "是否显示标题")
    @JsonProperty("ISDisplayTitle")
    private Boolean isDisplayTitle;

    @Schema(description = "父级ID")
    @JsonProperty("ParentID")
    private Long parentId;

    @Schema(description = "排序号")
    @JsonProperty("SortNum")
    private Integer sortNum;

    @Schema(description = "小图")
    @JsonProperty("PhotoSmall")
    private String photoSmall;

    @Schema(description = "分类模式")
    @JsonProperty("CategoryModel")
    private Integer categoryModel;

    @Schema(description = "内容模式")
    @JsonProperty("ContentModel")
    private Integer contentModel;

    @Schema(description = "是否根节点")
    @JsonProperty("IsRoot")
    private Boolean isRoot;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "创建人ID")
    @JsonProperty("CreatorID")
    private Long creatorId;

    @Schema(description = "创建时间")
    @JsonProperty("Createtime")
    private LocalDateTime createtime;

    @Schema(description = "修改人")
    @JsonProperty("UpdateUser")
    private String updateUser;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdateUserID")
    private Long updateUserId;

    @Schema(description = "修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;
}
