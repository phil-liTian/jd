package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 报名字段DTO
 */
@Data
@Schema(description = "报名字段")
public class PromotionSignFieldDTO {

    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Name")
    @Schema(description = "字段英文名称")
    private String name;

    @JsonProperty("PromotionSignFieldType")
    @Schema(description = "字段类型")
    private Integer promotionSignFieldType;

    @JsonProperty("Desc")
    @Schema(description = "中文说明")
    private String desc;

    @JsonProperty("Type")
    @Schema(description = "输入类型")
    private Integer type;

    @JsonProperty("FieldSource")
    @Schema(description = "字段来源")
    private Integer fieldSource;

    @JsonProperty("Icon")
    @Schema(description = "图标")
    private String icon;

    @JsonProperty("PlaceHolder")
    @Schema(description = "占位提示")
    private String placeHolder;

    @JsonProperty("MinLength")
    @Schema(description = "字段最小长度")
    private Integer minLength;

    @JsonProperty("MaxLength")
    @Schema(description = "字段最大长度")
    private Integer maxLength;

    @JsonProperty("IsMust")
    @Schema(description = "是否必选字段")
    private Boolean isMust;

    @JsonProperty("Sort")
    @Schema(description = "排序")
    private Integer sort;

    @JsonProperty("Rank")
    @Schema(description = "排序权重")
    private Integer rank;

    @JsonProperty("IsSingleSelected")
    @Schema(description = "是否单选")
    private Boolean isSingleSelected;

    @JsonProperty("RefID")
    @Schema(description = "关联BasicData->ID")
    private Long refID;

    @JsonProperty("IsChecked")
    @Schema(description = "是否默认勾选")
    private Boolean isChecked;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "记录创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;
}