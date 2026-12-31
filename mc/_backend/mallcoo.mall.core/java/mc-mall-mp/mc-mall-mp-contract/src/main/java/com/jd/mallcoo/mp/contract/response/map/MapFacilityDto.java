package com.jd.mallcoo.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 商场公共设施DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场公共设施")
public class MapFacilityDto {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @JsonProperty("ClassID")
    @Schema(description = "分类ID")
    private String classId;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("IconForSearch")
    @Schema(description = "搜索页图标")
    private String iconForSearch;

    @JsonProperty("IconForMap")
    @Schema(description = "地图页图标")
    private String iconForMap;

    @JsonProperty("IsDefault")
    @Schema(description = "是否是默认")
    private Boolean isDefault;

    @JsonProperty("SortNum")
    @Schema(description = "排序")
    private Integer sortNum;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("Status")
    @Schema(description = "状态 1、启用  0、 禁用")
    private Integer status;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorId;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorId;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    @JsonProperty("UpdateTime")
    @Schema(description = "修改时间")
    private LocalDateTime updateTime;
}