package com.jd.mallcoo.open.api.web.model.aigc;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 工具调用历史DTO
 */
@Data
public class ToolHistory {

    /**
     * 工具ID
     */
    @JsonProperty("ToolCallID")
    private String toolCallId;

    /**
     * 工具名
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 内容
     */
    @JsonProperty("Content")
    private String content;
}
