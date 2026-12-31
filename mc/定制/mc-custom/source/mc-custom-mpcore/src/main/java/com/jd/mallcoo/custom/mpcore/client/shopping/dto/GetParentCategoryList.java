package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-27
 */
public class GetParentCategoryList {

    /**
     * 商场id
     */
    @JsonProperty("MallId")
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
