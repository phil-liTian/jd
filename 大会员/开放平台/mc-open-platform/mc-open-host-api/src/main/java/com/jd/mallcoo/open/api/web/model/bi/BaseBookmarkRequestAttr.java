package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * Bookmark属性请求基类
 */
@Data
public class BaseBookmarkRequestAttr {
    /**
     * 请求头信息
     */
    @JsonProperty("Header")
    private Header header;

    /**
     * 项目ID
     */
    @JsonProperty("ProjectID")
    private Long projectId;

    /**
     * API ID
     */
    @JsonProperty("ApiID")
    private String apiId;
}
