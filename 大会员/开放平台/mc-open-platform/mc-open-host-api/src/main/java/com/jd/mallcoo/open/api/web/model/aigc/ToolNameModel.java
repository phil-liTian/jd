package com.jd.mallcoo.open.api.web.model.aigc;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 工具名称入参Model
 */
@Data
public class ToolNameModel {

    /**
     * 工具类型
     */
    @JsonProperty("Type")
    private String type;

    /**
     * 工具名称
     */
    @JsonProperty("Name")
    private String name;
}
