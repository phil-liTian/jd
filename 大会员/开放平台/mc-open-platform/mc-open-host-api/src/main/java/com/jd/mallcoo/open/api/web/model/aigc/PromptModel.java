package com.jd.mallcoo.open.api.web.model.aigc;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * Prompt模型
 */
@Data
public class PromptModel {

    /**
     * 内容
     */
    @JsonProperty("Content")
    private String content;

    /**
     * 排序
     */
    @JsonProperty("Index")
    private Integer index;
}
