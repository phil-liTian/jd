package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
public class SelectLabelRequest extends BaseMallIDRequest {
    /**
     * 1，大标签
     * 2.小标签
     */
    @JsonProperty(value = "Type")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
