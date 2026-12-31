package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 基础参数
 */
@Data
@Schema(description = "基础参数")
public class BaseParam {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("UpdatorID")
    @Schema(description = "更新人ID")
    private Long updatorID;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    /**
     * 创建人名称
     */
    @JsonProperty("Creator")
    @Schema(description = "创建人名称")
    private String creator;
}
