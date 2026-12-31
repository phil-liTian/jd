package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 区域同步配置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区域同步配置信息")
public class RegionSyncConfigDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("RegionUrl")
    @Schema(description = "同步地址")
    private String regionUrl;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;
}