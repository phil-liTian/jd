package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场基础信息DTO
 */
@Data
@Schema(description = "商场基础信息DTO")
public class MallBaseInfoModel {

    /**
     * 子集团ID
     */
    @JsonProperty("SubGroupID")
    @Schema(description = "子集团ID")
    private Long subGroupID;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 商场ID
     */
    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;

    /**
     * 商场名称
     */
    @JsonProperty("Name")
    @Schema(description = "商场名称")
    private String name;

    /**
     * 商场Logo
     */
    @JsonProperty("Logo")
    @Schema(description = "商场Logo")
    private String logo;

}
