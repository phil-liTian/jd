package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 团购分类返回实体
 */
@Data
@Schema(description = "团购分类返回实体")
public class TuanClassifyModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private String id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;
}
