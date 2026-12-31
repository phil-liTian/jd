package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 状态日志DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "状态日志")
public class StatusLogDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("TableType")
    @Schema(description = "表类型")
    private Integer tableType;

    @JsonProperty("BeforeStatus")
    @Schema(description = "变更前状态")
    private Integer beforeStatus;

    @JsonProperty("AfterStatus")
    @Schema(description = "变更后状态")
    private Integer afterStatus;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Desc")
    @Schema(description = "描述")
    private String desc;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}
