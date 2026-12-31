package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 快捷回复DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "快捷回复")
public class MallQAFastReplyDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("Content")
    @Schema(description = "内容")
    private String content;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("IsDel")
    @Schema(description = "是否删除")
    private Boolean isDel;
}
