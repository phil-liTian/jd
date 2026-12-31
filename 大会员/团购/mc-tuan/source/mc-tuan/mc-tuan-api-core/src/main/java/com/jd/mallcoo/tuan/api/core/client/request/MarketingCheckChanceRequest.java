package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

@Accessors(chain = true)
@Data
public class MarketingCheckChanceRequest {
    @JsonProperty("MallId")
    private long mallId;

    @JsonProperty("BusinessType")
    private int businessType;

    @JsonProperty("GoodsId")
    private long goodsId;

    @JsonProperty("UserId")
    private long userId;
}
