package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 应用模板项DTO
 * 对齐完整 AppTemplete 实体结构（含 RowConfig），供旧版 rowedit.js selTmpl/getAppTempleteByID 读取
 */
@Data
@Schema(description = "应用模板项")
public class AppTemplateItemDto {

    @Schema(description = "模板ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "所属商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "所属商场ID列表")
    @JsonProperty("MallIDList")
    private List<Long> mallIDList;

    @Schema(description = "模板编号")
    @JsonProperty("TemplateID")
    private String templateID;

    @Schema(description = "模板名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "模板缩略图")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "模板样式类")
    @JsonProperty("TmplClass")
    private String tmplClass;

    @Schema(description = "模板Html源码")
    @JsonProperty("HtmlCode")
    private String htmlCode;

    @Schema(description = "行配置")
    @JsonProperty("RowConfig")
    private Row rowConfig;

    @Schema(description = "模板类型列表")
    @JsonProperty("TypeList")
    private List<Integer> typeList;

    @Schema(description = "行列表类型")
    @JsonProperty("RowListType")
    private Integer rowListType;

    @Schema(description = "排序")
    @JsonProperty("Rank")
    private Integer rank;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "描述")
    @JsonProperty("Desc")
    private String desc;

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
