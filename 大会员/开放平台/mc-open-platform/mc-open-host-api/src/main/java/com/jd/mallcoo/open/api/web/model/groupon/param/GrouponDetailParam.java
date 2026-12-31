package com.jd.mallcoo.open.api.web.model.groupon.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 团购详情参数
 */
@Data
public class GrouponDetailParam {
    /**
     * 团购ID
     */
    @JsonProperty("GrouponID")
    private Long grouponID;
}
