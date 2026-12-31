package com.jd.mallcoo.mp.host.mp.contract.request.region;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存区域请求
 */
@Data
@Schema(description = "保存区域请求")
public class RegionSaveRequest {

    @JsonProperty("entity")
    @Schema(description = "区域实体")
    private RegionEntity entity;

    @JsonProperty("isAdd")
    @Schema(description = "是否新增")
    private String isAdd;

    @JsonProperty("beforRegionID")
    @Schema(description = "修改前的区域ID")
    private String beforRegionID;

    @Data
    @Schema(description = "区域实体")
    public static class RegionEntity {

        @JsonProperty("ID")
        @Schema(description = "区域ID")
        private Long id;

        @JsonProperty("Name")
        @Schema(description = "区域名称")
        private String name;

        @JsonProperty("Depth")
        @Schema(description = "深度（1-省，2-市，3-区）")
        private Integer depth;

        @JsonProperty("ZipCode")
        @Schema(description = "邮编")
        private String zipCode;

        @JsonProperty("ParentID")
        @Schema(description = "父级ID")
        private Long parentID;
    }
}
