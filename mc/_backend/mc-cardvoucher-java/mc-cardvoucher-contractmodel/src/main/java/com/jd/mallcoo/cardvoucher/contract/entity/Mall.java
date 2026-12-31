package com.jd.mallcoo.cardvoucher.contract.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场信息
 * 对应 C#: Mc.Mall.Entity.Mall
 * 数据库: SP_Mall.Mall
 */
@Data
@Schema(description = "商场信息")
public class Mall {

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

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 子集团ID
     */
    @JsonProperty("SubGroupID")
    @Schema(description = "子集团ID")
    private Long subGroupID;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
