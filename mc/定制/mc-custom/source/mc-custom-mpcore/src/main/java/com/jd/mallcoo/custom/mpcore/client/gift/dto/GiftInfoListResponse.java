package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GiftInfoListResponse extends ResponseModel<List<GiftInfoModel>> {
    @JsonProperty("c")
    public Long Count;
}
