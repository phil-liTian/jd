package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 通用参数
 */
@Data
public class CommonParam {
    /**
     * 参数
     */
    @JsonProperty("Param")
    private String param;
}
