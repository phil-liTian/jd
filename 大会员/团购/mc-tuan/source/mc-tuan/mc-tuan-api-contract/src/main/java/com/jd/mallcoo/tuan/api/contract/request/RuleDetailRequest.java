package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import lombok.Data;

/**
 * 券规则详情查询
 */
@Data
public class RuleDetailRequest extends UserRequestBase {
    /**
     * 券规则Id
     */
    @JsonProperty("CVRID")
    private long cvrid;
}
