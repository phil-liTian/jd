package com.jd.mallcoo.cardvoucher.contract.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场业态
 */
@Data
public class MallCommercialType {

    /**
     * 业态ID
     */
    @JsonProperty("ID")
    @Schema(description = "业态ID")
    private Long id;

    /**
     * 父级ID (顶级则为0)
     */
    @JsonProperty("ParentId")
    @Schema(description = "父级ID (顶级则为0)")
    private Integer parentId;

    /**
     * 业态名称
     */
    @JsonProperty("Name")
    @Schema(description = "业态名称")
    private String name;

    public MallCommercialType() {
    }

    public MallCommercialType(Long id, Integer parentId, String name) {
        this.id = id;
        this.parentId = parentId;
        this.name = name;
    }
}
