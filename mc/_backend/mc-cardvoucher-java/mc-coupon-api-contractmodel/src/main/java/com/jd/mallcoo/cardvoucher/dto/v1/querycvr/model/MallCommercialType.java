package com.jd.mallcoo.cardvoucher.dto.v1.querycvr.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 商场业态
 */
@Data
@Schema(description = "商场业态")
public class MallCommercialType implements Serializable {

    private static final long serialVersionUID = 1L;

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
}
