package com.jd.mallcoo.cardvoucher.contract.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 入口实体
 */
@Data
@Schema(description = "入口实体")
public class Entrance implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 入口ID
     */
    @JsonProperty("ID")
    @Schema(description = "入口ID")
    private Long id;

    /**
     * 入口名称
     */
    @JsonProperty("Name")
    @Schema(description = "入口名称")
    private String name;

    /**
     * 入口类型
     */
    @JsonProperty("Type")
    @Schema(description = "入口类型")
    private Integer type;

    /**
     * 入口链接
     */
    @JsonProperty("Url")
    @Schema(description = "入口链接")
    private String url;
}
