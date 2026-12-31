package com.jd.mallcoo.open.api.web.model.dev.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取应用列表参数
 */
@Data
public class GetAppListParam {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;
}
