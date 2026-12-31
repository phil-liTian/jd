package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 区间项
 */
@Data
public class RangeItem {
    /**
     * 开始值
     */
    @JsonProperty("Start")
    private Double start;

    /**
     * 结束值
     */
    @JsonProperty("End")
    private Double end;

    /**
     * 别名
     */
    @JsonProperty("Alias")
    private String alias;
}
