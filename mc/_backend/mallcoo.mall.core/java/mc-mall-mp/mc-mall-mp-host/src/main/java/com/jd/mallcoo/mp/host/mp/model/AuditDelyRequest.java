package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 审核入参
 */
@Data
@Schema(description = "审核延期请求")
public class AuditDelyRequest {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 审核意见
     */
    @JsonProperty("Desc")
    @Schema(description = "审核意见")
    private String desc;

    /**
     * 审核结果
     */
    @JsonProperty("IsPass")
    @Schema(description = "审核结果")
    private Boolean isPass;
}
