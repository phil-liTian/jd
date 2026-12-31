package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GiftCategoryRequest {
    @JsonProperty("mid")
    public Long MallID;
    @JsonProperty("pi")
    public Integer PageIndex;
    @JsonProperty("ps")
    public Integer PageSize;
}
