package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 业态分类信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业态分类信息")
public class MallCategoryDto {

    @JsonProperty("ID")
    @Schema(description = "分类ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("ParentID")
    @Schema(description = "父分类ID")
    private Integer parentID;

    @JsonProperty("Code")
    @Schema(description = "分类编码")
    private Integer code;

    @JsonProperty("Name")
    @Schema(description = "分类名称")
    private String name;

    @JsonProperty("Order")
    @Schema(description = "排序")
    private Integer order;

    @JsonProperty("Color")
    @Schema(description = "颜色")
    private String color;

    @JsonProperty("Icon")
    @Schema(description = "图标")
    private String icon;

    @JsonProperty("Level")
    @Schema(description = "层级")
    private Integer level;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    @JsonProperty("CategoryType")
    @Schema(description = "业态类型")
    private Integer categoryType;

    @JsonProperty("CategoryTag")
    @Schema(description = "业态标签")
    private Integer categoryTag;

    @JsonProperty("RefID")
    @Schema(description = "关联ID")
    private String refID;
}