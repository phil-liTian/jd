package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 识别元数据字段明细查询请求
 *
 * @author mallcoo
 */
public class MetadataFieldDetailRequest {

    /** 主表ID */
    @NotNull(message = "metadataId 不能为空")
    @Schema(description = "主表ID", required = true)
    private Long metadataId;

    public Long getMetadataId() { return metadataId; }
    public void setMetadataId(Long metadataId) { this.metadataId = metadataId; }
}