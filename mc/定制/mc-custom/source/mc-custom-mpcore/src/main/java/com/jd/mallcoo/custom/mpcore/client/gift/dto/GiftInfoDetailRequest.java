package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GiftInfoDetailRequest {

    @JsonProperty("mid")
    public Long MallID;
    @JsonProperty("gid")
    public Long GID;
    @JsonProperty("m")
    public Long UID;

    /// <summary>
    /// 折扣价ID
    /// </summary>
    @JsonProperty("did")
    public String DiscountID;
}
