package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 商场标签DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场标签")
public class MallTagDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    @JsonProperty("TagName")
    @Schema(description = "标签名称")
    private String tagName;

    @JsonProperty("TagType")
    @Schema(description = "标签类型")
    private Integer tagType;

    @JsonProperty("BusinessType")
    @Schema(description = "业务类型")
    private Integer businessType;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "更新人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
}
